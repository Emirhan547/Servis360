using Servis360.Entity.Entities.Common;

namespace Servis360.Entity.Entities;

public class ServiceComment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public Guid ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;
}