using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PartSystemApi.Models;

namespace PartSystemApi.Data
{
    public class PartSystemApiContext : DbContext
    {
        public PartSystemApiContext (DbContextOptions<PartSystemApiContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }

        public DbSet<Bracket> Brackets { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
    }
}
