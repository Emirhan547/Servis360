

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Configurations;

public class ServiceAssignmentConfiguration : IEntityTypeConfiguration<ServiceAssignment>
{
    public void Configure(EntityTypeBuilder<ServiceAssignment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasOne(x => x.ServiceRequest)
            .WithMany(x => x.Assignments)
            .HasForeignKey(x => x.ServiceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TechnicianProfile)
            .WithMany(x => x.Assignments)
            .HasForeignKey(x => x.TechnicianProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ServiceRequestId)
            .IsUnique()
            .HasFilter("[UnassignedAt] IS NULL AND [IsDeleted] = 0");

        builder.HasIndex(x => new
        {
            x.TechnicianProfileId,
            x.UnassignedAt
        });

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}