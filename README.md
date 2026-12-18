# BL_Inventory — IT Fleet & Asset Management Platform

**BL_Inventory** is a full-stack IT Fleet and Hardware Asset Management application built with **.NET** and **Blazor Interactive Auto** (combining fast initial Server rendering with seamless transition to client-side WebAssembly).

Designed with **zero third-party UI component libraries**, this project demonstrates deep mastery of native Blazor architecture, custom cookie authentication without ASP.NET Identity, Entity Framework Core fluent configurations, `QuickGrid` data tables, and pure Razor SVG data visualizations.

---

## Key Architectural Highlights

* **100% Native Blazor Stack:** Built exclusively with standard Blazor components, `QuickGrid`, Bootstrap 5, and Bootstrap Icons—no heavy external UI frameworks (no MudBlazor, Radzen, or Blazored dependencies).
* **Interactive Auto Dual-Service Pattern:**
  * Shared service contracts (`IAuthService`, `IUserService`, `IAssetService`, `IMaintenanceService`) reside in `BL_Inventory.Shared`.
  * **Server-side (`BL_Inventory`):** Services query SQL Server directly via `AppDbContext` (EF Core) during initial SignalR rendering and expose traditional RESTful MVC Controllers (`[ApiController]`).
  * **Client-side (`BL_Inventory.Client`):** WebAssembly services communicate seamlessly with the API via `HttpClient`.
* **Custom Authentication & State Persistence (No Identity):**
  * Custom OWASP-compliant PBKDF2-SHA512 password hashing (`350,000` iterations with cryptographic salt and constant-time verification).
  * HTTP-only, `SameSite=Strict` cookie authentication paired with a custom `PersistingServerAuthenticationStateProvider` and `PersistentClientAuthenticationStateProvider` (with automatic `/api/auth/me` session fallback when `prerender: false` is used).
* **Clean EF Core Data Modeling:**
  * Decoupled schema rules using `IEntityTypeConfiguration<T>` classes and deterministic data seeding.
  * Explicit soft-delete filtering (`!IsDeleted`) in business queries for full visibility and auditability (including Admin/Manager account restoration).
* **Pure Razor SVG Analytics & CSV Export:**
  * Custom responsive SVG bar charts rendered directly via Razor syntax on the management dashboard.
  * Generic, UTF-8 BOM-compliant CSV exporter (`CsvExporter`) allowing instant client-side downloads from any filtered `QuickGrid`.

---

## Core Features & Role-Based Access Control (RBAC)

The platform enforces three distinct security tiers (**Admin**, **Manager**, **User**):

### 1. Employee (`User`)
* **Personal Workspace Dashboard:** Quick overview of assigned hardware, open support tickets, and available company stock.
* **Asset Catalog (`/catalog`):** Browse available IT equipment, hardware specifications, and real-time stock status.
* **My Assets (`/my-assets`):** View assigned devices, serial numbers, and warranty expiration alerts.
* **Maintenance Tickets (`/my-tickets`):** Report hardware issues on assigned devices and track repair progress.
* **Profile Management (`/profile`, `/change-password`):** Update personal/address information (with live authentication cookie claim refresh) and change password.

### 2. IT Fleet Manager (`Manager`)
* *Includes all User capabilities, plus:*
* **Fleet Overview Dashboard (`/`):** Real-time KPIs (total active assets, total fleet purchase value, repair expenses, expiring warranties within 60 days) and SVG category distribution charts.
* **Manage Assets (`/manage/assets`):** Full CRUD for IT hardware, unique `AssetTag` and `SerialNumber` enforcement, employee assignment, post-return inspection workflows (Available / In Maintenance / Lost), soft-archiving, and filtered CSV export.
* **Assignment Audit Trail (`/manage/assignments`):** Chronological, immutable history logging every assignment, return, maintenance dispatch, and retirement—tracking both the target employee and the manager who performed the action.
* **Maintenance Management (`/manage/tickets`):** Create tickets for any asset, log repair costs, and resolve tickets while automatically restoring asset availability.
* **Staff Account Moderation (`/admin/users-management`):** View users, deactivate, or restore standard `User` accounts.

### 3. System Administrator (`Admin`)
* *Includes all Manager capabilities, plus:*
* **Full Role Management (`/admin/users-management`):** Promote or demote users between `Admin`, `Manager`, and `User` roles, and manage all account statuses (with built-in safeguards preventing self-demotion or self-deletion).

---

## Solution Structure

```text
BL_Inventory/
├── BL_Inventory/                  # ASP.NET Core Host & Server Project
│   ├── Components/                # App.razor, Routes, Server Layout (NavMenu)
│   ├── Controllers/               # MVC API Controllers (Auth, Users, Assets, Maintenance)
│   ├── Data/                      # AppDbContext & IEntityTypeConfiguration<T> classes
│   ├── Entities/                  # EF Core Domain Entities (User, Role, Asset, AssignmentHistory, MaintenanceTicket)
│   ├── Security/                  # PasswordHasher & PersistingServerAuthenticationStateProvider
│   ├── Services/                  # Server-side EF Core service implementations
│   └── wwwroot/js/                # Native Fetch & Blob CSV download helpers
│
├── BL_Inventory.Client/           # Blazor WebAssembly Client Project
│   ├── Helpers/                   # Generic CsvExporter utility
│   ├── Layout/                    # MainLayout & AuthDisplay
│   ├── Pages/                     # InteractiveAuto Razor pages (Auth, Dashboard, Assets, Maintenance, Admin, Profile)
│   ├── Security/                  # PersistentClientAuthenticationStateProvider
│   └── Services/                  # HttpClient service implementations & custom ToastService
│
└── BL_Inventory.Shared/           # Shared Class Library
    ├── DTOs/                      # Request/Response DTOs & ServiceResponse<T> wrapper
    ├── Enums/                     # UserRole, AssetCategory, AssetStatus, AssignmentAction
    └── Interfaces/                # Shared service contracts
```

---

## Getting Started

### Prerequisites
* [.NET 9 or .NET 10 SDK](https://microsoft.com)
* SQL Server (LocalDB, Express, or Developer Edition)

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com
   cd BL_Inventory
   ```

2. **Configure the Database Connection**
   Update the `DefaultConnection` string in `BL_Inventory/appsettings.json` to point to your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_Inventory_Db;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. **Apply Entity Framework Core Migrations**

   Roles (Admin, Manager, User) and default administrator account:
    * **Via .NET CLI** :
        ```bash
        dotnet ef migrations add InitialCreate --project BL_Inventory
        dotnet ef database update --project BL_Inventory
        ```
   * **Ou via la Package Manager Console** :
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```

4. **Run the Application**

   ```bash
   dotnet run --project BL_Inventory
   ```

### Default Administrator Credentials
The database seed automatically creates the initial **Admin** account:
* **Email:** `admin@admin.com`
* **Password:** `Test1234?`

---

## License

This project is open-source and available under the [MIT License](LICENSE).
