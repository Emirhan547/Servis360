namespace Servis360.Business.Dtos.ServiceCategoryDtos;

public sealed record CreateServiceCategoryDto(
    string Name,
    string? Description);