using BL_Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Inventory.Data.Configurations
{
    public class MaintenanceTicketConfiguration : IEntityTypeConfiguration<MaintenanceTicket>
    {
        public void Configure(EntityTypeBuilder<MaintenanceTicket> builder)
        {
            builder.ToTable("MaintenanceTickets");

            builder.HasKey(mt => mt.Id);

            builder.Property(mt => mt.IssueDescription)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(mt => mt.ResolutionNotes)
                .HasMaxLength(1000);

            builder.Property(mt => mt.RepairCost)
                .HasPrecision(18, 2);

            builder.Property(mt => mt.ReportedAt)
                .IsRequired();

            builder.Property(mt => mt.IsResolved)
                .HasDefaultValue(false);

            // Relationship: MaintenanceTicket -> Asset
            builder.HasOne(mt => mt.Asset)
                .WithMany(a => a.MaintenanceTickets)
                .HasForeignKey(mt => mt.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: MaintenanceTicket -> ReportedByUser
            builder.HasOne(mt => mt.ReportedByUser)
                .WithMany()
                .HasForeignKey(mt => mt.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
