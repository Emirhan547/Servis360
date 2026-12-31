namespace Servis360.Business.Dtos.ServiceAttachmentDtos;

public sealed record CreateServiceAttachmentDto(
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    Stream Content);