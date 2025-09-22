using Car_Booking.Models;
using Microsoft.EntityFrameworkCore;
namespace Car_Booking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options) { }

        public  DbSet<Signup> SignUps { get; set; }

        public DbSet<Admin> Admins { get; set; }
    }
}
