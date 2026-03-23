using Microsoft.EntityFrameworkCore;
using ServiceBookingApp.Models;

namespace ServiceBookingApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Booking> Bookings { get; set; }
    }
}