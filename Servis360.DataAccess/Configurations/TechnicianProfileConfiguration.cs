using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Configurations;

public class TechnicianProfileConfiguration : IEntityTypeConfiguration<TechnicianProfile>
{
    public void Configure(EntityTypeBuilder<TechnicianProfile> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EmployeeNumber).HasMaxLength(50);
        builder.Property(x => x.Specialization).HasMaxLength(150);
        builder.Property(x => x.IsAvailable).HasDefaultValue(true);
        builder.HasOne(x => x.AppUser).WithOne(x => x.TechnicianProfile)
            .HasForeignKey<TechnicianProfile>(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
