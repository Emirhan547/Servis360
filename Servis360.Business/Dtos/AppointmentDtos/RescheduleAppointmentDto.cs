namespace Servis360.Business.Dtos.AppointmentDtos;

public sealed record RescheduleAppointmentDto(DateTimeOffset StartsAt,DateTimeOffset EndsAt,string? Notes);