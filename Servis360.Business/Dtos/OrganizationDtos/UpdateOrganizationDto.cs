

namespace Servis360.Business.Dtos.OrganizationDtos;

public sealed record UpdateOrganizationDto(
    string Name,
    string TaxNumber,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? City,
    string? District,
    bool IsActive);

