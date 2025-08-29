using Microsoft.EntityFrameworkCore;
using Bar.Models;

namespace Bar.Data
{
    public class Context : DbContext
    {
    
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Drinks> Drinks { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}