using BL_Inventory.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Inventory.Shared.DTOs.Users
{
    public class UpdateUserRoleRequestDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public UserRole NewRole { get; set; }
    }
}
