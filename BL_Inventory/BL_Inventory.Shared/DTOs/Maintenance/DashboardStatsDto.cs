using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Maintenance
{
    public class DashboardStatsDto
    {
        public int TotalActiveAssets { get; set; }
        public int AvailableAssets { get; set; }
        public int AssignedAssets { get; set; }
        public int InMaintenanceAssets { get; set; }
        public int LostOrStolenAssets { get; set; }

        public int TotalActiveUsers { get; set; }
        public int OpenTicketsCount { get; set; }
        public int ExpiringWarrantiesCount { get; set; }

        public decimal TotalFleetValue { get; set; }
        public decimal TotalRepairCosts { get; set; }

        public Dictionary<string, int> AssetsByCategory { get; set; } = [];
    }
}
