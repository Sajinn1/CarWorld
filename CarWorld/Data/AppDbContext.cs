using CarWorld.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CarWorld.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<CarItem> Cars { get; set; }
    }
}
