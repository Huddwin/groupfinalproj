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
    public class OrderItem : IEntity
    {
        public int OrderItemId { get; set; } 

        public int OrderId { get; set; }

        public int MenuItemId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        [StringLength(200)]
        public string? SpecialInstructions { get; set; }

        [NotMapped]
        public int Id => OrderItemId;
    }
}
