using ItemManagementSystem.Service.Model;
using System.Data.Entity;


namespace ItemManagementSystem.Services
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("ItemDbConnection") { }

        public DbSet<Item> Items { get; set; }
    }
}
