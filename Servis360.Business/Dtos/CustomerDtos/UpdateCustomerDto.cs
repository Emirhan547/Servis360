

namespace Servis360.Business.Dtos.CustomerDtos;

public sealed record UpdateCustomerDto(
    string Name,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? City,
    string? District,
    bool IsActive);