using lab10_restapi.models;
using Microsoft.EntityFrameworkCore;

namespace lab10_restapi.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}