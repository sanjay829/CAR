using System;
using Car_Booking.Data;
using Car_Booking.Models;
using Car_Booking.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
namespace Car_Booking.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        public UserRepository(IDbContextFactory<AppDbContext> contextFactory) 
        {
            _contextFactory = contextFactory;
        }



        public void SignUp(SignUpDto singnupDto)
        {
            var db = _contextFactory.CreateDbContext();

            if (db.SignUps.Any(u=> u.MailId == singnupDto.MailId))
            {
                throw new Exception("Email already exist");
            }

            var hasher = new PasswordHasher<Signup>();
            var user = new Signup {
                UserName= singnupDto.UserName, 
                MailId = singnupDto.MailId,
                Password = hasher.HashPassword(null, singnupDto.Password),
                Role="User"
            };
            db.SignUps.Add(user);
            db.SaveChanges();
            
        }



        public Signup? Login(string UEmailId, string UPassword)
        {
            var db= _contextFactory.CreateDbContext();

            var user = db.SignUps.FirstOrDefault(u=> u.MailId == UEmailId );

            if (user == null) 
            { 
                 throw new Exception($"Failed to login {UEmailId}");
            }

            var hasher =new PasswordHasher<Signup>();


            var result =hasher.VerifyHashedPassword(user, user.Password,UPassword);

            return result == PasswordVerificationResult.Success ? user : null;
        }
    }
}
