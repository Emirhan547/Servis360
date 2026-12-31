 using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.ServiceCommentDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;

namespace Servis360.Business.Services.ServiceCommentServices;

public sealed class ServiceCommentService(
    AppDbContext context,
    IHttpContextAccessor httpContextAccessor) : IServiceCommentService
{
    public async Task<Result<ResultServiceCommentDto>> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceCommentDto dto,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Result<ResultServiceCommentDto>.Unauthorized(
                "Yorum eklemek için oturum açmalısınız.");

        var author = await GetOrganizationUserAsync(
            userId.Value, organizationId, cancellationToken);

        if (author is null)
            return Result<ResultServiceCommentDto>.Forbidden(
                "Bu organizasyonda yorum ekleme yetkiniz bulunmuyor.");

        var serviceRequest = await context.ServiceRequests
            .FirstOrDefaultAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (serviceRequest is null)
            return Result<ResultServiceCommentDto>.NotFound(
                "Servis talebi bulunamadı.");

        var comment = new ServiceComment
        {
            ServiceRequestId = serviceRequestId,
            Content = dto.Content
        };

        await context.ServiceComments.AddAsync(
            comment, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceCommentDto>.Success(
            MapToDto(comment, author));
    }

    public async Task<Result<List<ResultServiceCommentDto>>> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Result<List<ResultServiceCommentDto>>.Unauthorized(
                "Yorumları görüntülemek için oturum açmalısınız.");

        var author = await GetOrganizationUserAsync(
            userId.Value, organizationId, cancellationToken);

        if (author is null)
            return Result<List<ResultServiceCommentDto>>.Forbidden(
                "Bu organizasyona erişim yetkiniz bulunmuyor.");

        var serviceRequestExists = await context.ServiceRequests
            .AnyAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (!serviceRequestExists)
            return Result<List<ResultServiceCommentDto>>.NotFound(
                "Servis talebi bulunamadı.");

        var comments = await ProjectToDto(
                context.ServiceComments
                    .AsNoTracking()
                    .Where(x => x.ServiceRequestId == serviceRequestId)
                    .OrderByDescending(x => x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<ResultServiceCommentDto>>.Success(comments);
    }

    public async Task<Result<ResultServiceCommentDto>> GetByIdAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Result<ResultServiceCommentDto>.Unauthorized(
                "Yorumları görüntülemek için oturum açmalısınız.");

        var author = await GetOrganizationUserAsync(
            userId.Value, organizationId, cancellationToken);

        if (author is null)
            return Result<ResultServiceCommentDto>.Forbidden(
                "Bu organizasyona erişim yetkiniz bulunmuyor.");

        var comment = await ProjectToDto(
                context.ServiceComments
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == commentId &&
                        x.ServiceRequestId == serviceRequestId &&
                        x.ServiceRequest.OrganizationId == organizationId))
            .FirstOrDefaultAsync(cancellationToken);

        if (comment is null)
            return Result<ResultServiceCommentDto>.NotFound(
                "Yorum bulunamadı.");

        return Result<ResultServiceCommentDto>.Success(comment);
    }

    public async Task<Result<ResultServiceCommentDto>> UpdateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        UpdateServiceCommentDto dto,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Result<ResultServiceCommentDto>.Unauthorized(
                "Yorum düzenlemek için oturum açmalısınız.");

        var author = await GetOrganizationUserAsync(
            userId.Value, organizationId, cancellationToken);

        if (author is null)
            return Result<ResultServiceCommentDto>.Forbidden(
                "Bu organizasyona erişim yetkiniz bulunmuyor.");

        var comment = await context.ServiceComments
            .FirstOrDefaultAsync(
                x => x.Id == commentId &&
                     x.ServiceRequestId == serviceRequestId &&
                     x.ServiceRequest.OrganizationId == organizationId,
                cancellationToken);

        if (comment is null)
            return Result<ResultServiceCommentDto>.NotFound(
                "Yorum bulunamadı.");

        if (comment.CreatedByUserId != userId.Value)
            return Result<ResultServiceCommentDto>.Forbidden(
                "Yalnızca kendi yorumunuzu düzenleyebilirsiniz.");

        comment.Content = dto.Content;

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceCommentDto>.Success(
            MapToDto(comment, author));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Result<bool>.Unauthorized(
                "Yorum silmek için oturum açmalısınız.");

        var author = await GetOrganizationUserAsync(
            userId.Value, organizationId, cancellationToken);

        if (author is null)
            return Result<bool>.Forbidden(
                "Bu organizasyona erişim yetkiniz bulunmuyor.");

        var comment = await context.ServiceComments
            .FirstOrDefaultAsync(
                x => x.Id == commentId &&
                     x.ServiceRequestId == serviceRequestId &&
                     x.ServiceRequest.OrganizationId == organizationId,
                cancellationToken);

        if (comment is null)
            return Result<bool>.NotFound(
                "Yorum bulunamadı.");

        if (comment.CreatedByUserId != userId.Value)
            return Result<bool>.Forbidden(
                "Yalnızca kendi yorumunuzu silebilirsiniz.");

        context.ServiceComments.Remove(comment);

        await context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private Guid? GetCurrentUserId()
    {
        var user = httpContextAccessor.HttpContext?.User;

        var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? user?.FindFirst("sub")?.Value;

        return Guid.TryParse(userId, out var id) ? id : null;
    }

    private Task<AppUser?> GetOrganizationUserAsync(
        Guid userId,
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        return context.Users.FirstOrDefaultAsync(
            x => x.Id == userId &&
                 x.OrganizationId == organizationId &&
                 x.IsActive,
            cancellationToken);
    }

    private IQueryable<ResultServiceCommentDto> ProjectToDto(
        IQueryable<ServiceComment> query)
    {
        return query.Select(x => new ResultServiceCommentDto(
            x.Id,
            x.Content,
            x.CreatedByUserId,
            context.Users
                .Where(user => (Guid?)user.Id == x.CreatedByUserId)
                .Select(user => user.FirstName + " " + user.LastName)
                .FirstOrDefault(),
            x.CreatedAt,
            x.UpdatedAt));
    }

    private static ResultServiceCommentDto MapToDto(
        ServiceComment comment,
        AppUser author)
    {
        return new ResultServiceCommentDto(
            comment.Id,
            comment.Content,
            comment.CreatedByUserId,
            $"{author.FirstName} {author.LastName}",
            comment.CreatedAt,
            comment.UpdatedAt);
    }
}