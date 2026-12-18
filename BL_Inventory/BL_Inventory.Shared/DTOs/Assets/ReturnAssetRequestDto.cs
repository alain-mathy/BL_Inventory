using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Assets
{
    public class ReturnAssetRequestDto
    {
        [Required]
        public int AssetId { get; set; }

        public AssetStatus NewStatus { get; set; } = AssetStatus.Available;

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
