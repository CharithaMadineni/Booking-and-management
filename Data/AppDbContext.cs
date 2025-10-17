using EventManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace EventManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking>Bookings{ get; set; }
    }
}

