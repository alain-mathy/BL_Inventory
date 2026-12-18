using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Assets
{
    public class AssignmentHistoryDto
    {
        public int Id { get; set; }
        public AssignmentAction Action { get; set; }
        public DateTime ActionDate { get; set; }
        public string? Notes { get; set; }

        public int AssetId { get; set; }
        public string AssetTag { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;

        public string? TargetUserName { get; set; }
        public string PerformedByUserName { get; set; } = string.Empty;
    }
}
