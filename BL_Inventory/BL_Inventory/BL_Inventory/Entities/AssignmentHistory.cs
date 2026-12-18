using BL_Inventory.Shared.Enums;

namespace BL_Inventory.Entities
{
    public class AssignmentHistory
    {
        public int Id { get; set; }
        public AssignmentAction Action { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        public int AssetId { get; set; }
        public Asset Asset { get; set; } = default!;

        // The user who received or returned the asset (nullable if action is retirement/maintenance)
        public int? TargetUserId { get; set; }
        public User? TargetUser { get; set; }

        // The Admin or Manager who executed the action
        public int PerformedByUserId { get; set; }
        public User PerformedByUser { get; set; } = default!;
    }
}
