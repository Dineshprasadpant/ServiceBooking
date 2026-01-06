using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Models;
namespace ServiceBooking.API.Data
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ProviderAvailability> ProviderAvailabilities { get; set; }

    }
}
