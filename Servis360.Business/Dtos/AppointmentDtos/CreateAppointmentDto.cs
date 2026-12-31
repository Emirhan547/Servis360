namespace Servis360.Business.Dtos.AppointmentDtos;

public sealed record CreateAppointmentDto(DateTimeOffset StartsAt,DateTimeOffset EndsAt,string? Notes);