using Microsoft.EntityFrameworkCore;
using Mission6.Models;

namespace Mission6.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // You can add seed data here later.
        }
    }
}