using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.ServiceRequestDtos;

public sealed record ChangeServiceRequestStatusDto(
    ServiceRequestStatus NewStatus,
    string? Note);