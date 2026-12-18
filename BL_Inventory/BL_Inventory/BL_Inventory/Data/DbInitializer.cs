using BL_Inventory.Entities;
using BL_Inventory.Security;
using BL_Inventory.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace BL_Inventory.Data
{
    public static class DbInitializer
    {
        public static async Task SeedDemoDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            // Ensure database is created/migrated
            await dbContext.Database.MigrateAsync();

            // Skip demo seeding if assets already exist
            if (await dbContext.Assets.AnyAsync())
            {
                return;
            }

            var defaultPasswordHash = passwordHasher.HashPassword("Test1234?");
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            // 1. Seed Demo Users (1 Manager + 3 Employees)
            var manager = new User
            {
                FirstName = "Sarah",
                LastName = "Connor",
                Email = "manager@inventory.com",
                PasswordHash = defaultPasswordHash,
                RoleId = (int)UserRole.Manager,
                City = "Namur",
                PostalCode = "5000",
                Street = "Rue de Fer",
                HouseNumber = "14",
                CreatedAt = now.AddMonths(-6),
                LastLogin = now.AddHours(-2)
            };

            var user1 = new User
            {
                FirstName = "Lucas",
                LastName = "Dubois",
                Email = "lucas.dubois@inventory.com",
                PasswordHash = defaultPasswordHash,
                RoleId = (int)UserRole.User,
                City = "Brussels",
                PostalCode = "1000",
                Street = "Avenue Louise",
                HouseNumber = "120",
                CreatedAt = now.AddMonths(-4),
                LastLogin = now.AddDays(-1)
            };

            var user2 = new User
            {
                FirstName = "Emma",
                LastName = "Laurent",
                Email = "emma.laurent@inventory.com",
                PasswordHash = defaultPasswordHash,
                RoleId = (int)UserRole.User,
                City = "Liège",
                PostalCode = "4000",
                Street = "Place Saint-Lambert",
                HouseNumber = "8",
                CreatedAt = now.AddMonths(-3),
                LastLogin = now.AddDays(-3)
            };

            var user3 = new User
            {
                FirstName = "Thomas",
                LastName = "Peeters",
                Email = "thomas.peeters@inventory.com",
                PasswordHash = defaultPasswordHash,
                RoleId = (int)UserRole.User,
                City = "Antwerp",
                PostalCode = "2000",
                Street = "Meir",
                HouseNumber = "45",
                CreatedAt = now.AddMonths(-2)
            };

            dbContext.Users.AddRange(manager, user1, user2, user3);
            await dbContext.SaveChangesAsync();

            // 2. Seed Demo IT Assets
            var assets = new List<Asset>
            {
                new()
                {
                    AssetTag = "IT-LAP-001",
                    SerialNumber = "C02ZN1X9MD6R",
                    Name = "MacBook Pro 16\"",
                    Brand = "Apple",
                    Model = "M3 Pro",
                    Specifications = "36GB RAM, 1TB SSD, Space Black, AZERTY BE",
                    Category = AssetCategory.Laptop,
                    Status = AssetStatus.Assigned,
                    PurchaseDate = today.AddMonths(-8),
                    PurchasePrice = 2999.00m,
                    WarrantyExpirationDate = today.AddMonths(16),
                    AssignedToUserId = user1.Id,
                    CreatedAt = now.AddMonths(-8)
                },
                new()
                {
                    AssetTag = "IT-LAP-002",
                    SerialNumber = "5CG2419XYZ",
                    Name = "ThinkPad X1 Carbon Gen 11",
                    Brand = "Lenovo",
                    Model = "21HM",
                    Specifications = "32GB RAM, 512GB NVMe, Core i7-1365U",
                    Category = AssetCategory.Laptop,
                    Status = AssetStatus.Assigned,
                    PurchaseDate = today.AddMonths(-14),
                    PurchasePrice = 1850.00m,
                    WarrantyExpirationDate = today.AddDays(25), // Expiring soon alert!
                    AssignedToUserId = user2.Id,
                    CreatedAt = now.AddMonths(-14)
                },
                new()
                {
                    AssetTag = "IT-LAP-003",
                    SerialNumber = "9KL8821DELL",
                    Name = "Dell XPS 15 9530",
                    Brand = "Dell",
                    Model = "XPS 9530",
                    Specifications = "32GB RAM, 1TB SSD, OLED 3.5K Touch",
                    Category = AssetCategory.Laptop,
                    Status = AssetStatus.Available,
                    PurchaseDate = today.AddMonths(-3),
                    PurchasePrice = 2290.00m,
                    WarrantyExpirationDate = today.AddMonths(21),
                    Notes = "Freshly imaged with Windows 11 Pro.",
                    CreatedAt = now.AddMonths(-3)
                },
                new()
                {
                    AssetTag = "IT-MON-001",
                    SerialNumber = "CN0U2723DE11",
                    Name = "UltraSharp 27 4K USB-C Hub",
                    Brand = "Dell",
                    Model = "U2723QE",
                    Specifications = "27\" IPS Black, 3840x2160, 90W PD",
                    Category = AssetCategory.Monitor,
                    Status = AssetStatus.Assigned,
                    PurchaseDate = today.AddMonths(-8),
                    PurchasePrice = 649.00m,
                    WarrantyExpirationDate = today.AddMonths(28),
                    AssignedToUserId = user1.Id,
                    CreatedAt = now.AddMonths(-8)
                },
                new()
                {
                    AssetTag = "IT-MON-002",
                    SerialNumber = "LG34WQ88C09",
                    Name = "UltraWide 34\" Curved QHD",
                    Brand = "LG",
                    Model = "34WN80C-B",
                    Specifications = "34\" 3440x1440, USB-C, sRGB 99%",
                    Category = AssetCategory.Monitor,
                    Status = AssetStatus.Available,
                    PurchaseDate = today.AddMonths(-5),
                    PurchasePrice = 520.00m,
                    WarrantyExpirationDate = today.AddMonths(19),
                    CreatedAt = now.AddMonths(-5)
                },
                new()
                {
                    AssetTag = "IT-PHN-001",
                    SerialNumber = "F2LZN998IPH15",
                    Name = "iPhone 15 Pro",
                    Brand = "Apple",
                    Model = "A3102",
                    Specifications = "256GB, Natural Titanium, 5G",
                    Category = AssetCategory.Smartphone,
                    Status = AssetStatus.Assigned,
                    PurchaseDate = today.AddMonths(-6),
                    PurchasePrice = 1229.00m,
                    WarrantyExpirationDate = today.AddMonths(6),
                    AssignedToUserId = manager.Id,
                    CreatedAt = now.AddMonths(-6)
                },
                new()
                {
                    AssetTag = "IT-DSK-001",
                    SerialNumber = "HPZ2G900441",
                    Name = "Z2 Tower G9 Workstation",
                    Brand = "HP",
                    Model = "Z2 G9",
                    Specifications = "64GB DDR5, 2TB NVMe, RTX A4000, Core i9",
                    Category = AssetCategory.Desktop,
                    Status = AssetStatus.InMaintenance,
                    PurchaseDate = today.AddMonths(-18),
                    PurchasePrice = 3150.00m,
                    WarrantyExpirationDate = today.AddDays(40), // Expiring soon alert!
                    AssignedToUserId = user3.Id,
                    Notes = "Liquid cooling pump noise under heavy load.",
                    CreatedAt = now.AddMonths(-18)
                },
                new()
                {
                    AssetTag = "IT-TAB-001",
                    SerialNumber = "DMPX992IPAD",
                    Name = "iPad Air 11\" M2",
                    Brand = "Apple",
                    Model = "MUWC3",
                    Specifications = "128GB, Wi-Fi, Space Gray + Apple Pencil",
                    Category = AssetCategory.Tablet,
                    Status = AssetStatus.Available,
                    PurchaseDate = today.AddMonths(-2),
                    PurchasePrice = 719.00m,
                    WarrantyExpirationDate = today.AddMonths(22),
                    CreatedAt = now.AddMonths(-2)
                },
                new()
                {
                    AssetTag = "IT-NET-001",
                    SerialNumber = "FOC2519X0AB",
                    Name = "Catalyst 9200L 24-Port PoE+",
                    Brand = "Cisco",
                    Model = "C9200L-24P-4G",
                    Specifications = "24x 1G PoE+, 4x 1G SFP Uplinks, Rackmount",
                    Category = AssetCategory.Network,
                    Status = AssetStatus.Assigned,
                    PurchaseDate = today.AddMonths(-12),
                    PurchasePrice = 2450.00m,
                    WarrantyExpirationDate = today.AddMonths(48),
                    AssignedToUserId = manager.Id,
                    Notes = "Installed in Server Room Rack B2.",
                    CreatedAt = now.AddMonths(-12)
                },
                new()
                {
                    AssetTag = "IT-ACC-001",
                    SerialNumber = "LOGI-MX3S-771",
                    Name = "MX Master 3S & MX Keys Combo",
                    Brand = "Logitech",
                    Model = "Business Edition",
                    Specifications = "Logi Bolt USB Receiver, Graphite, AZERTY",
                    Category = AssetCategory.Accessory,
                    Status = AssetStatus.LostOrStolen,
                    PurchaseDate = today.AddMonths(-10),
                    PurchasePrice = 219.00m,
                    Notes = "Reported lost during train commute.",
                    CreatedAt = now.AddMonths(-10)
                }
            };

            dbContext.Assets.AddRange(assets);
            await dbContext.SaveChangesAsync();

            // 3. Seed Assignment Audit History
            dbContext.AssignmentHistories.AddRange(
                new AssignmentHistory
                {
                    AssetId = assets[0].Id,
                    TargetUserId = user1.Id,
                    PerformedByUserId = manager.Id,
                    Action = AssignmentAction.Assigned,
                    ActionDate = now.AddMonths(-7),
                    Notes = "Onboarding hardware pack delivered."
                },
                new AssignmentHistory
                {
                    AssetId = assets[1].Id,
                    TargetUserId = user2.Id,
                    PerformedByUserId = manager.Id,
                    Action = AssignmentAction.Assigned,
                    ActionDate = now.AddMonths(-3),
                    Notes = "Assigned with docking station and sleeve."
                },
                new AssignmentHistory
                {
                    AssetId = assets[2].Id,
                    TargetUserId = user3.Id,
                    PerformedByUserId = manager.Id,
                    Action = AssignmentAction.Returned,
                    ActionDate = now.AddDays(-12),
                    Notes = "Returned after project completion; wiped and ready for stock."
                },
                new AssignmentHistory
                {
                    AssetId = assets[6].Id,
                    TargetUserId = user3.Id,
                    PerformedByUserId = manager.Id,
                    Action = AssignmentAction.SentToMaintenance,
                    ActionDate = now.AddDays(-3),
                    Notes = "Sent to bench for cooling system diagnostics."
                }
                );
            await dbContext.SaveChangesAsync();

            // 4. Seed Maintenance Tickets
            dbContext.MaintenanceTickets.AddRange(
            new MaintenanceTicket
            {
                AssetId = assets[6].Id,
                ReportedByUserId = user3.Id,
                IssueDescription = "Workstation emits loud rattling noise from top radiator and thermal throttles during compilation.",
                ReportedAt = now.AddDays(-3),
                IsResolved = false
            },
            new MaintenanceTicket
            {
                AssetId = assets[1].Id,
                ReportedByUserId = user2.Id,
                IssueDescription = "Left USB-C charging port intermittently disconnects when cable moves.",
                ReportedAt = now.AddDays(-1),
                IsResolved = false
            },
            new MaintenanceTicket
            {
                AssetId = assets[0].Id,
                ReportedByUserId = user1.Id,
                IssueDescription = "Keycap 'E' sticking slightly after dust exposure.",
                ResolutionNotes = "Cleaned butterfly mechanism with compressed air and replaced keycap.",
                RepairCost = 45.00m,
                ReportedAt = now.AddMonths(-2),
                ResolvedAt = now.AddMonths(-2).AddDays(2),
                IsResolved = true
            }
            );
            await dbContext.SaveChangesAsync();
        }
    }
}
