namespace BL_Inventory.Entities
{
    public class MaintenanceTicket
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
        public string? ResolutionNotes { get; set; }
        public decimal? RepairCost { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public bool IsResolved { get; set; } = false;

        public int AssetId { get; set; }
        public Asset Asset { get; set; } = default!;

        public int ReportedByUserId { get; set; }
        public User ReportedByUser { get; set; } = default!;
    }
}
