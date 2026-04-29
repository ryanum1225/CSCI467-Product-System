using Microsoft.EntityFrameworkCore;
using PartSystem.Models;
using PartSystem.Models.Legacy;

namespace PartSystem.Data
{
    public class PartsDbContext : DbContext
    {
        public PartsDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }

        public DbSet<Bracket> Brackets { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<PartsOrdered> PartsOrdered { get; set; }
        public DbSet<Quantity> Inventory { get; set; }
        public DbSet<Purchaseable> AvailableForPurchase { get; set; }


    }
}
