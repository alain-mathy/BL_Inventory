using BL_Inventory.Shared.Enums;

namespace BL_Inventory.Entities
{
    public class Asset
    {
        public int Id { get; set; }
        public string AssetTag { get; set; } = string.Empty; // e.g., "IT-LAP-0042" (Unique)
        public string SerialNumber { get; set; } = string.Empty; // Manufacturer S/N (Unique)
        public string Name { get; set; } = string.Empty; // e.g., "MacBook Pro 16 M3"
        public string Brand { get; set; } = string.Empty; // e.g., "Apple", "Dell", "Lenovo"
        public string? Model { get; set; }
        public string? Specifications { get; set; } // e.g., "32GB RAM, 1TB SSD"

        public AssetCategory Category { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Available;

        public DateOnly PurchaseDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateOnly? WarrantyExpirationDate { get; set; }

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Current owner (Nullable because an asset can be in stock)
        public int? AssignedToUserId { get; set; }
        public User? AssignedToUser { get; set; }

        public ICollection<AssignmentHistory> AssignmentHistories { get; set; } = [];
        public ICollection<MaintenanceTicket> MaintenanceTickets { get; set; } = [];
    }
}
