namespace Servis360.Business.Dtos.ServiceAttachmentDtos;

public sealed record ResultServiceAttachmentDto(
    Guid Id,
    Guid ServiceRequestId,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    DateTimeOffset CreatedAt);