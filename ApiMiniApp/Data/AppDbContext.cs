using ApiMiniApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Organizer> Organizers { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
    }
}



