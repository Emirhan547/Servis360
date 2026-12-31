using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.AppointmentDtos;

public sealed record ChangeAppointmentStatusDto(AppointmentStatus NewStatus);