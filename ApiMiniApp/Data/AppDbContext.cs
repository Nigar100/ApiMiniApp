using ApiMiniApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }
    }
}


