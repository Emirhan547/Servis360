using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Common;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Entity.Entities;

public class ServiceStatusHistory : BaseEntity
{
    public ServiceRequestStatus? PreviousStatus { get; set; }
    public ServiceRequestStatus NewStatus { get; set; }
    public string? Note { get; set; }
    public Guid ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;
}