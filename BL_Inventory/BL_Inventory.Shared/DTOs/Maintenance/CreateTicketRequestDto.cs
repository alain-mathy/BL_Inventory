using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Maintenance
{
    public class CreateTicketRequestDto
    {
        [Required(ErrorMessage = "Please select an asset.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid asset.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Please describe the issue.")]
        [MaxLength(1000)]
        public string IssueDescription { get; set; } = string.Empty;

        /// <summary>
        /// If true (and allowed by role), immediately sets the asset status to InMaintenance.
        /// </summary>
        public bool SetAssetInMaintenance { get; set; } = true;
    }

}
