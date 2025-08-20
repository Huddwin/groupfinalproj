//Group 18 CPRG211
//OOP2 Spring 2025 
//Huddwin A., Crescia D., Helanie D., Dominique L.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagementSystem.Models
{
    public class Staff : IEntity
    {
        public int StaffId { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = "";

        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [Required, StringLength(30)]
        public string Role { get; set; } = "";

        [NotMapped]
        public int Id => StaffId;
    }
}
