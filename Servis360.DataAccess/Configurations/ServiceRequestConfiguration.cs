

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.DataAccess.Configurations;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RequestNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(3000);

        builder.Property(x => x.ServiceAddress)
            .HasMaxLength(500);

        builder.Property(x => x.City)
            .HasMaxLength(100);

        builder.Property(x => x.District)
            .HasMaxLength(100);

        builder.Property(x => x.Priority)
            .HasDefaultValue(ServicePriority.Normal);

        builder.Property(x => x.Status)
            .HasDefaultValue(ServiceRequestStatus.Pending);

        builder.HasOne(x => x.Organization)
            .WithMany(x => x.ServiceRequests)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.ServiceRequests)
            .HasForeignKey(x => new { x.OrganizationId, x.CustomerId })
            .HasPrincipalKey(x => new { x.OrganizationId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ServiceCategory)
            .WithMany(x => x.ServiceRequests)
            .HasForeignKey(x => new { x.OrganizationId, x.ServiceCategoryId })
            .HasPrincipalKey(x => new { x.OrganizationId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.OrganizationId,
            x.RequestNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.OrganizationId,
            x.Status,
            x.CreatedAt
        });

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
