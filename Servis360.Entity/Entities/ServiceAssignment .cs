using Servis360.Entity.Entities.Common;

namespace Servis360.Entity.Entities;

public class ServiceAssignment : BaseEntity
{
    public DateTimeOffset? UnassignedAt { get; set; }
    public string? Notes { get; set; }
    public Guid ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;
    public Guid TechnicianProfileId { get; set; }
    public TechnicianProfile TechnicianProfile { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = null!;
}