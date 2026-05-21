using _21May.Models;
using Microsoft.EntityFrameworkCore;

namespace _21May.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

         public DbSet<Products>products { get; set; }
    }
}
