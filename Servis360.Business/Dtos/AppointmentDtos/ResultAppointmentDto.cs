using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Dtos.AppointmentDtos;

public sealed record ResultAppointmentDto(Guid Id,DateTimeOffset StartsAt,DateTimeOffset EndsAt,AppointmentStatus Status,
                                          string? Notes,
                                          Guid ServiceAssignmentId,
                                          Guid ServiceRequestId,
                                          string RequestNumber,
                                          Guid TechnicianProfileId,
                                          string TechnicianName,
                                          DateTimeOffset CreatedAt);