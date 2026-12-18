using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Maintenance
{
    public class ResolveTicketRequestDto
    {
        [Required]
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Resolution notes are required.")]
        [MaxLength(1000)]
        public string ResolutionNotes { get; set; } = string.Empty;

        [Range(0, 100000, ErrorMessage = "Repair cost must be a positive amount.")]
        public decimal? RepairCost { get; set; }

        /// <summary>
        /// Restores asset status to Assigned (if it has an owner) or Available (if in stock).
        /// </summary>
        public bool RestoreAssetAvailability { get; set; } = true;
    }
}
