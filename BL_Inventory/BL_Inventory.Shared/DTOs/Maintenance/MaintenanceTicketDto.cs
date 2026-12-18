using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Maintenance
{
    public class MaintenanceTicketDto
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
        public string? ResolutionNotes { get; set; }
        public decimal? RepairCost { get; set; }
        public DateTime ReportedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public bool IsResolved { get; set; }

        public int AssetId { get; set; }
        public string AssetTag { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public AssetStatus AssetStatus { get; set; }

        public int ReportedByUserId { get; set; }
        public string ReportedByUserName { get; set; } = string.Empty;

    }
}
