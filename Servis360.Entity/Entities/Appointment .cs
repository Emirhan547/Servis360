using Servis360.Entity.Entities.Common;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Entity.Entities;

public class Appointment : BaseEntity
{
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public string? Notes { get; set; }
    public Guid ServiceAssignmentId { get; set; }
    public ServiceAssignment ServiceAssignment { get; set; } = null!;
}