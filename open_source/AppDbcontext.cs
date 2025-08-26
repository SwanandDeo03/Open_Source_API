using Microsoft.EntityFrameworkCore;
using OpenSourceApi.Models;
using Microsoft.EntityFrameworkCore.InMemory;

namespace OpenSourceApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
