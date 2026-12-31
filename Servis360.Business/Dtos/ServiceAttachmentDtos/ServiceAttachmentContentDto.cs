namespace Servis360.Business.Dtos.ServiceAttachmentDtos;

public sealed record ServiceAttachmentContentDto(
    Stream Content,
    string FileName,
    string ContentType,
    long FileSizeBytes);