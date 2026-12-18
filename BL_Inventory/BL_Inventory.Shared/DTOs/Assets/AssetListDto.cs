using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Assets
{
    public class AssetListDto
    {
        public int Id { get; set; }
        public string AssetTag { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? Specifications { get; set; }
        public AssetCategory Category { get; set; }
        public AssetStatus Status { get; set; }
        public DateOnly PurchaseDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateOnly? WarrantyExpirationDate { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }

        public int? AssignedToUserId { get; set; }
        public string? AssignedToUserName { get; set; }
        public string? AssignedToUserEmail { get; set; }
        public int OpenTicketsCount { get; set; }
    }
}
