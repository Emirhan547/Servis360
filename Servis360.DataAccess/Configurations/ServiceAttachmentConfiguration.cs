using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Configurations;

public class ServiceAttachmentConfiguration : IEntityTypeConfiguration<ServiceAttachment>
{
    public void Configure(EntityTypeBuilder<ServiceAttachment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.FileSizeBytes)
            .IsRequired();

        builder.HasOne(x => x.ServiceRequest)
            .WithMany(x => x.Attachments)
            .HasForeignKey(x => x.ServiceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StorageKey)
            .IsUnique();

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_ServiceAttachments_FileSize",
                "[FileSizeBytes] > 0"));

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}