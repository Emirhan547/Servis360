namespace Servis360.Business.Dtos.TechnicianProfileDtos;

public sealed record CreateTechnicianProfileDto(
    Guid AppUserId,
    string? EmployeeNumber,
    string? Specialization);