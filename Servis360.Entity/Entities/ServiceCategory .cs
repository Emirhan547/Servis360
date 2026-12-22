using Servis360.Entity.Entities.Common;

namespace Servis360.Entity.Entities;

public class ServiceCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = null!;
}