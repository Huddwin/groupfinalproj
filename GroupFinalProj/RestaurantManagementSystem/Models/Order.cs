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
    public class Order : IEntity
    {
        public int OrderId { get; set; }

        public int TableId { get; set; }

        public DateTime OrderTime { get; set; } = DateTime.Now;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Open";

        [NotMapped]
        public int Id => OrderId;
    }
}
