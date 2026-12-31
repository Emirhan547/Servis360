namespace Servis360.Business.Dtos.ServiceAssignmentDtos;

public sealed record ResultServiceAssignmentDto(
    Guid Id,
    Guid ServiceRequestId,
    string RequestNumber,
    Guid TechnicianProfileId,
    string TechnicianName,
    string? EmployeeNumber,
    string? Specialization,
    string? Notes,
    DateTimeOffset AssignedAt,
    DateTimeOffset? UnassignedAt);