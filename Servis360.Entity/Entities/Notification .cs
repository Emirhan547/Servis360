
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Common;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Entity.Entities;

public class Notification : BaseEntity
{   
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTimeOffset? ReadAt { get; set; }
    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;
    public Guid? ServiceRequestId { get; set; }
    public ServiceRequest? ServiceRequest { get; set; }
}