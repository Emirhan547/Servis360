using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Configurations;

public class ServiceStatusHistoryConfiguration : IEntityTypeConfiguration<ServiceStatusHistory>
{
    public void Configure(EntityTypeBuilder<ServiceStatusHistory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Note)
            .HasMaxLength(1000);

        builder.HasOne(x => x.ServiceRequest)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.ServiceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ServiceRequestId,
            x.CreatedAt
        });

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}