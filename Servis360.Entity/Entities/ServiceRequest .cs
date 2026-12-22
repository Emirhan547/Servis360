using Servis360.Entity.Entities.Common;
using Servis360.Entity.Entities.Enums;
namespace Servis360.Entity.Entities;
public class ServiceRequest : BaseEntity
{
    public string RequestNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ServicePriority Priority { get; set; } = ServicePriority.Normal;
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;
    public string? ServiceAddress { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public Guid ServiceCategoryId { get; set; }
    public ServiceCategory ServiceCategory { get; set; } = null!;
    public ICollection<ServiceAssignment> Assignments { get; set; } = null!;
    public ICollection<ServiceStatusHistory> StatusHistories { get; set; } = null!;
    public ICollection<ServiceComment> Comments { get; set; } = null!;
    public ICollection<ServiceAttachment> Attachments { get; set; } = null!;
}