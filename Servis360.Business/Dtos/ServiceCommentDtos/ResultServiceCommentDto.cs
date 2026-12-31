namespace Servis360.Business.Dtos.ServiceCommentDtos;

public sealed record ResultServiceCommentDto(
    Guid Id,
    string Content,
    Guid? AuthorUserId,
    string? AuthorName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);