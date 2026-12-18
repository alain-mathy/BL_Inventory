using BL_Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Inventory.Data.Configurations
{
    public class AssignmentHistoryConfiguration : IEntityTypeConfiguration<AssignmentHistory>
    {
        public void Configure(EntityTypeBuilder<AssignmentHistory> builder)
        {
            builder.ToTable("AssignmentHistories");

            builder.HasKey(ah => ah.Id);

            builder.Property(ah => ah.Action)
                .IsRequired();

            builder.Property(ah => ah.ActionDate)
                .IsRequired();

            builder.Property(ah => ah.Notes)
                .HasMaxLength(500);

            // Relationship: AssignmentHistory -> Asset
            builder.HasOne(ah => ah.Asset)
                .WithMany(a => a.AssignmentHistories)
                .HasForeignKey(ah => ah.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: AssignmentHistory -> TargetUser (Employee receiving/returning the asset)
            builder.HasOne(ah => ah.TargetUser)
                .WithMany(u => u.AssignmentHistories)
                .HasForeignKey(ah => ah.TargetUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship: AssignmentHistory -> PerformedByUser (Admin/Manager who logged the action)
            builder.HasOne(ah => ah.PerformedByUser)
                .WithMany()
                .HasForeignKey(ah => ah.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
