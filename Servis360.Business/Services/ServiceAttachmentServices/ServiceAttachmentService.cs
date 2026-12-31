using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Servis360.Business.Dtos.ServiceAttachmentDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.DataAccess.Storage;
using Servis360.Entity.Entities;

namespace Servis360.Business.Services.ServiceAttachmentServices;

public sealed class ServiceAttachmentService(
    AppDbContext context,
    IFileStorageService fileStorage,
    ILogger<ServiceAttachmentService> logger)
    : IServiceAttachmentService
{
    private const long MaxFileSize = 10 * 1024 * 1024;

    public async Task<Result<ResultServiceAttachmentDto>> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceAttachmentDto dto,
        CancellationToken cancellationToken = default)
    {
        var serviceRequestExists = await context.ServiceRequests
            .AnyAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (!serviceRequestExists)
            return Result<ResultServiceAttachmentDto>.NotFound(
                "Servis talebi bulunamadı.");

        if (dto.FileSizeBytes <= 0 || dto.FileSizeBytes > MaxFileSize)
            return Result<ResultServiceAttachmentDto>.Fail(
                "Dosya boyutu geçersiz. En fazla 10 MB dosya yüklenebilir.");

        var extension = GetExtension(dto.ContentType);

        if (extension is null)
            return Result<ResultServiceAttachmentDto>.Fail(
                "Desteklenmeyen dosya türü.");

        if (dto.Content is null || !dto.Content.CanRead)
            return Result<ResultServiceAttachmentDto>.Fail(
                "Dosya içeriği okunamıyor.");

        MemoryStream? bufferedStream = null;
        long? originalPosition = null;
        var contentStream = dto.Content;

        try
        {
            if (contentStream.CanSeek)
            {
                originalPosition = contentStream.Position;
                contentStream.Position = 0;
            }
            else
            {
                bufferedStream = new MemoryStream();

                await contentStream.CopyToAsync(
                    bufferedStream,
                    cancellationToken);

                bufferedStream.Position = 0;
                contentStream = bufferedStream;
            }

            if (contentStream.Length != dto.FileSizeBytes)
                return Result<ResultServiceAttachmentDto>.Fail(
                    "Gönderilen dosyanın boyut bilgisi tutarsız.");

            var header = new byte[12];

            var bytesRead = await contentStream.ReadAsync(
                header.AsMemory(),
                cancellationToken);

            contentStream.Position = 0;

            if (!HasValidSignature(
                    header,
                    bytesRead,
                    dto.ContentType))
            {
                return Result<ResultServiceAttachmentDto>.Fail(
                    "Dosyanın gerçek içeriği belirtilen dosya türüyle eşleşmiyor.");
            }

            var originalFileName = SanitizeFileName(dto.OriginalFileName);

            var storageKey = $"{Guid.NewGuid():N}{extension}";

            var attachment = new ServiceAttachment
            {
                ServiceRequestId = serviceRequestId,
                OriginalFileName = originalFileName,
                StorageKey = storageKey,
                ContentType = dto.ContentType.ToLowerInvariant(),
                FileSizeBytes = dto.FileSizeBytes
            };

            await fileStorage.SaveAsync(
                storageKey,
                contentStream,
                cancellationToken);

            try
            {
                await context.ServiceAttachments.AddAsync(
                    attachment,
                    cancellationToken);

                await context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                try
                {
                    await fileStorage.DeleteAsync(
                        storageKey,
                        cancellationToken);
                }
                catch (Exception cleanupException)
                {
                    logger.LogError(
                        cleanupException,
                        "Veritabanı kaydı başarısız olduğu için oluşturulan dosya temizlenemedi. StorageKey: {StorageKey}",
                        storageKey);
                }

                throw;
            }

            return Result<ResultServiceAttachmentDto>.Success(
                MapToDto(attachment));
        }
        finally
        {
            if (originalPosition.HasValue)
                dto.Content.Position = originalPosition.Value;

            if (bufferedStream is not null)
                await bufferedStream.DisposeAsync();
        }
    }

    public async Task<Result<List<ResultServiceAttachmentDto>>> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default)
    {
        var serviceRequestExists = await context.ServiceRequests
            .AnyAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (!serviceRequestExists)
            return Result<List<ResultServiceAttachmentDto>>.NotFound(
                "Servis talebi bulunamadı.");

        var attachments = await context.ServiceAttachments
            .AsNoTracking()
            .Where(x => x.ServiceRequestId == serviceRequestId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ResultServiceAttachmentDto(
                x.Id,
                x.ServiceRequestId,
                x.OriginalFileName,
                x.ContentType,
                x.FileSizeBytes,
                x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<ResultServiceAttachmentDto>>.Success(
            attachments);
    }

    public async Task<Result<ServiceAttachmentContentDto>> DownloadAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        CancellationToken cancellationToken = default)
    {
        var attachment = await context.ServiceAttachments
            .AsNoTracking()
            .Where(x =>
                x.Id == attachmentId &&
                x.ServiceRequestId == serviceRequestId &&
                x.ServiceRequest.OrganizationId == organizationId)
            .Select(x => new
            {
                x.StorageKey,
                x.OriginalFileName,
                x.ContentType,
                x.FileSizeBytes
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attachment is null)
            return Result<ServiceAttachmentContentDto>.NotFound(
                "Dosya eki bulunamadı.");

        var content = await fileStorage.OpenReadAsync(
            attachment.StorageKey,
            cancellationToken);

        if (content is null)
            return Result<ServiceAttachmentContentDto>.NotFound(
                "Dosyanın fiziksel içeriği depolamada bulunamadı.");

        return Result<ServiceAttachmentContentDto>.Success(
            new ServiceAttachmentContentDto(
                content,
                attachment.OriginalFileName,
                attachment.ContentType,
                attachment.FileSizeBytes));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        CancellationToken cancellationToken = default)
    {
        var attachment = await context.ServiceAttachments
            .FirstOrDefaultAsync(
                x => x.Id == attachmentId &&
                     x.ServiceRequestId == serviceRequestId &&
                     x.ServiceRequest.OrganizationId == organizationId,
                cancellationToken);

        if (attachment is null)
            return Result<bool>.NotFound(
                "Dosya eki bulunamadı.");

        var storageKey = attachment.StorageKey;

        context.ServiceAttachments.Remove(attachment);

        await context.SaveChangesAsync(cancellationToken);

        try
        {
            await fileStorage.DeleteAsync(
                storageKey,
                cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Dosya veritabanından kaldırıldı ancak fiziksel depolamadan silinemedi. StorageKey: {StorageKey}",
                storageKey);
        }

        return Result<bool>.Success(true);
    }

    private static string? GetExtension(string contentType)
    {
        return contentType.Trim().ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "application/pdf" => ".pdf",
            _ => null
        };
    }

    private static bool HasValidSignature(
        byte[] header,
        int length,
        string contentType)
    {
        return contentType.Trim().ToLowerInvariant() switch
        {
            "image/jpeg" =>
                length >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            "image/png" =>
                length >= 8 &&
                header.Take(8).SequenceEqual(
                    new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

            "image/webp" =>
                length >= 12 &&
                header.Take(4).SequenceEqual(
                    new byte[] { 0x52, 0x49, 0x46, 0x46 }) &&
                header.Skip(8).Take(4).SequenceEqual(
                    new byte[] { 0x57, 0x45, 0x42, 0x50 }),

            "application/pdf" =>
                length >= 5 &&
                header.Take(5).SequenceEqual(
                    new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }),

            _ => false
        };
    }

    private static string SanitizeFileName(string fileName)
    {
        var normalized = fileName.Replace('\\', '/');
        var safeFileName = normalized.Split('/').LastOrDefault();

        return string.IsNullOrWhiteSpace(safeFileName)
            ? "attachment"
            : safeFileName;
    }

    private static ResultServiceAttachmentDto MapToDto(
        ServiceAttachment attachment)
    {
        return new ResultServiceAttachmentDto(
            attachment.Id,
            attachment.ServiceRequestId,
            attachment.OriginalFileName,
            attachment.ContentType,
            attachment.FileSizeBytes,
            attachment.CreatedAt);
    }
}