// Group 18 CPRG211
// OOP2 Spring 2025
// Huddwin A., Crescia D., Helanie D., Dominique L.

using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Models;
using MenuItemModel = RestaurantManagementSystem.Models.MenuItem;

namespace RestaurantManagementSystem.Data
{
    public class RestaurantDbContext : DbContext
    {
        public DbSet<MenuItemModel> MenuItems { get; set; } = default!;
        public DbSet<Table> Tables { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        public DbSet<OrderItem> OrderItems { get; set; } = default!;
        public DbSet<Staff> Staffs { get; set; } = default!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=restaurant.db");
            }
        }
    }
}
