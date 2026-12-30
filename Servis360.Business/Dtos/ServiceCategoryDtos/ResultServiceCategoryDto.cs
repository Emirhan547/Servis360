namespace Servis360.Business.Dtos.ServiceCategoryDtos;

public sealed record ResultServiceCategoryDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedAt);