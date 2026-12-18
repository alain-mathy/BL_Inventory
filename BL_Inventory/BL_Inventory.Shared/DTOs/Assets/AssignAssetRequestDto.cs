using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Assets
{
    public class AssignAssetRequestDto
    {
        [Required]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Please select a target user.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid user.")]
        public int TargetUserId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
