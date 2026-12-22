using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.DataAccess.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasDefaultValue(AppointmentStatus.Scheduled);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasOne(x => x.ServiceAssignment)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.ServiceAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ServiceAssignmentId,
            x.StartsAt
        });

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Appointments_DateRange",
                "[EndsAt] > [StartsAt]"));

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}