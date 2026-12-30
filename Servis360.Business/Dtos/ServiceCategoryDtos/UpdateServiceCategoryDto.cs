namespace Servis360.Business.Dtos.ServiceCategoryDtos;

public sealed record UpdateServiceCategoryDto(
    string Name,
    string? Description,
    bool IsActive);