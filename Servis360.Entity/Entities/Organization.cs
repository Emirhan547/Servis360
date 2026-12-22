using Servis360.Entity.Entities.Common;
namespace Servis360.Entity.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }

    public bool IsActive { get; set; } = true;
    public ICollection<AppUser> Users { get; set; } = null!;
    public ICollection<Customer> Customers { get; set; } = null!;
    public ICollection<ServiceCategory> ServiceCategories { get; set; } = null!;
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = null!;
}