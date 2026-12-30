namespace Servis360.Business.Dtos.CustomerDtos;

public sealed record CreateCustomerDto(
    string Name,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? City,
    string? District);
