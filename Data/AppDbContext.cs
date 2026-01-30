using Microsoft.EntityFrameworkCore;
using DbAppdata_controls.Models;

namespace DbAppdata_controls.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
    }
}