namespace Servis360.Business.Dtos.ServiceAssignmentDtos;

public sealed record CreateServiceAssignmentDto(
    Guid TechnicianProfileId,
    string? Notes);