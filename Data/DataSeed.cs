using Car_Booking.Models;
using Microsoft.AspNetCore.Identity;

namespace Car_Booking.Data
{
    public static class DataSeed
    {
        public static void SeedAdminUser(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!db.SignUps.Any(u => u.Role == "Admin"))
            {
                var hasher = new PasswordHasher<Signup>();
                var admin = new Signup
                {
                    UserName = "Admin",
                    MailId = "admin@mail.com",
                    Password = hasher.HashPassword(null, "AdminPassword123"),
                    Role = "Admin"
                };

                db.SignUps.Add(admin);
                db.SaveChanges();
                Console.WriteLine("✅ Admin user created: admin@mail.com / AdminPassword123");
            }
        }
    }
}
