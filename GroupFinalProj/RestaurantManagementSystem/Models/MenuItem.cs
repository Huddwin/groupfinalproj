//Group 18 CPRG211
//OOP2 Spring 2025 
//Huddwin A., Crescia D., Helanie D., Dominique L.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagementSystem.Models
{
    public class MenuItem : IEntity
    {
        public int MenuItemId { get; set; }  

        [Required, StringLength(60)]
        public string Name { get; set; } = "";

        [Range(0.01, 1000)]
        public decimal Price { get; set; }

        [Required, StringLength(200)]
        public string Description { get; set; } = "";

        [NotMapped]
        public int Id => MenuItemId;  
    }
}