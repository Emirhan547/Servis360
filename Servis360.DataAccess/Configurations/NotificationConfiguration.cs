using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.DataAccess.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.Type)
            .HasDefaultValue(NotificationType.General);

        builder.Property(x => x.IsRead)
            .HasDefaultValue(false);

        builder.HasOne(x => x.AppUser)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ServiceRequest)
            .WithMany()
            .HasForeignKey(x => x.ServiceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.AppUserId,
            x.IsRead,
            x.CreatedAt
        });

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}