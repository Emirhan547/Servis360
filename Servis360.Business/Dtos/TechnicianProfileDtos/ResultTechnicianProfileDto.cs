namespace Servis360.Business.Dtos.TechnicianProfileDtos;

public sealed record ResultTechnicianProfileDto(
    Guid Id,
    Guid AppUserId,
    string FirstName,
    string LastName,
    string? Email,
    string? PhoneNumber,
    string? EmployeeNumber,
    string? Specialization,
    bool IsAvailable,
    DateTimeOffset CreatedAt);