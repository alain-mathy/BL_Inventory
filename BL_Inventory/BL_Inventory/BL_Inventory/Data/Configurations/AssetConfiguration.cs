using BL_Inventory.Entities;
using BL_Inventory.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Inventory.Data.Configurations
{
    public class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {
        public void Configure(EntityTypeBuilder<Asset> builder)
        {
            builder.ToTable("Assets");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.AssetTag)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.SerialNumber)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(a => a.Brand)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Model)
                .HasMaxLength(100);

            builder.Property(a => a.Specifications)
                .HasMaxLength(500);

            builder.Property(a => a.Category)
                .IsRequired();

            builder.Property(a => a.Status)
                .IsRequired();

            builder.Property(a => a.PurchasePrice)
                .HasPrecision(18, 2);

            builder.Property(a => a.Notes)
                .HasMaxLength(1000);

            builder.Property(a => a.IsDeleted)
                .HasDefaultValue(false);

            // Indexes for uniqueness
            builder.HasIndex(a => a.AssetTag)
                .IsUnique();

            builder.HasIndex(a => a.SerialNumber)
                .IsUnique();

            // Relationship: Asset -> AssignedToUser (Optional)
            builder.HasOne(a => a.AssignedToUser)
                .WithMany(u => u.AssignedAssets)
                .HasForeignKey(a => a.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
