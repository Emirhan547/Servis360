using Microsoft.AspNetCore.Identity;

namespace Servis360.Entity.Entities;

public class AppUser : IdentityUser<Guid>
{
  

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Audit Properties
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = null!;
    public ICollection<Notification> Notifications { get; set; } = null!;
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public TechnicianProfile? TechnicianProfile { get; set; }
}