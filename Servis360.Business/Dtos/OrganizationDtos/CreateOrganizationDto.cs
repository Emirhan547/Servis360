namespace Servis360.Business.Dtos.OrganizationDtos;

public sealed record CreateOrganizationDto(
    string Name,
    string? TaxNumber,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? City,
    string? District);
