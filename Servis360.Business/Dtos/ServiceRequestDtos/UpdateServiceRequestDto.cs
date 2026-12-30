using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.ServiceRequestDtos;

public sealed record UpdateServiceRequestDto(
    string Title,
    string Description,
    ServicePriority Priority,
    string? ServiceAddress,
    string? City,
    string? District,
    Guid ServiceCategoryId);