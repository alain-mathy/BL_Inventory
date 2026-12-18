using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Inventory.Shared.Enums
{
    public enum AssignmentAction
    {
        Assigned = 1,
        Returned = 2,
        SentToMaintenance = 3,
        RestoredFromMaintenance = 4,
        Retired = 5
    }
}
