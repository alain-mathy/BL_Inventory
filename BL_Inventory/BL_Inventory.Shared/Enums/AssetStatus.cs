using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.Enums
{
    public enum AssetStatus
    {
        Available = 1,      // In stock, ready to be assigned
        Assigned = 2,       // Currently used by an employee
        InMaintenance = 3,  // Under repair or checkup
        Retired = 4,        // End of life, archived
        LostOrStolen = 5
    }
}
