using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Configurations;

public class ServiceCommentConfiguration : IEntityTypeConfiguration<ServiceComment>
{
    public void Configure(EntityTypeBuilder<ServiceComment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(3000);

        builder.HasOne(x => x.ServiceRequest)
            .WithMany(x => x.Comments)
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