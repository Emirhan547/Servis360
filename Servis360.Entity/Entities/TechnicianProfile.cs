using Servis360.Entity.Entities.Common;
namespace Servis360.Entity.Entities;

public class TechnicianProfile : BaseEntity
{
    public Guid AppUserId { get; set; }

    public string? EmployeeNumber { get; set; }
    public string? Specialization { get; set; }

    public bool IsAvailable { get; set; } = true;

    // Navigation Property
    public ICollection<ServiceAssignment> Assignments { get; set; } = null!;
    public AppUser AppUser { get; set; } = null!;
}
