
namespace Servis360.Business.Dtos.OrganizationDtos;

public sealed record ResultOrganizationDto(
    Guid Id,
    string Name,
    string? TaxNumber,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? City,
    string? District,
    bool IsActive,
    DateTimeOffset CreatedAt);

