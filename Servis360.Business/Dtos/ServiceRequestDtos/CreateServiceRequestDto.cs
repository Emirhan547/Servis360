using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.ServiceRequestDtos;

public sealed record CreateServiceRequestDto(
    string Title,
    string Description,
    ServicePriority Priority,
    string? ServiceAddress,
    string? City,
    string? District,
    Guid CustomerId,
    Guid ServiceCategoryId);