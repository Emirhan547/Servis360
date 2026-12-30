using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.ServiceRequestDtos;

public sealed record ResultServiceRequestDto(
    Guid Id,
    string RequestNumber,
    string Title,
    string Description,
    ServicePriority Priority,
    ServiceRequestStatus Status,
    string? ServiceAddress,
    string? City,
    string? District,
    Guid CustomerId,
    string CustomerName,
    Guid ServiceCategoryId,
    string ServiceCategoryName,
    DateTimeOffset CreatedAt);