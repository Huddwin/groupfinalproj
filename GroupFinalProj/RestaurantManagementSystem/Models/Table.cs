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
    public class Table : IEntity, IReservable
    {
        public int TableId { get; set; }

        [Required, StringLength(20)]
        public string Number { get; set; } = "";

        [Range(1, 20)]
        public int Capacity { get; set; } = 2;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Available";

        [NotMapped]
        public int Id => TableId;

        public void Reserve() => Status = "Reserved";
        public void Free() => Status = "Available";
    }
}
