using Servis360.Entity.Entities.Common;

namespace Servis360.Entity.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }

    public bool IsActive { get; set; } = true;
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = null!;
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
}