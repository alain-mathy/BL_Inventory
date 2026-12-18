using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Assets
{
    public class AssetFormDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Asset tag is required.")]
        [MaxLength(50)]
        public string AssetTag { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serial number is required.")]
        [MaxLength(100)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Asset name is required.")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Brand is required.")]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Model { get; set; }

        [MaxLength(500)]
        public string? Specifications { get; set; }

        [Required]
        public AssetCategory Category { get; set; } = AssetCategory.Laptop;

        [Required]
        public AssetStatus Status { get; set; } = AssetStatus.Available;

        [Required]
        public DateOnly PurchaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Range(0, 1000000, ErrorMessage = "Purchase price must be a positive amount.")]
        public decimal PurchasePrice { get; set; }

        public DateOnly? WarrantyExpirationDate { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}
