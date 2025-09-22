using Car_Booking.Data;
using Car_Booking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Car_Booking.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDbContextFactory<AppDbContext> _ContextFactory;


        public AdminRepository(IDbContextFactory<AppDbContext> ContextFactory)
        {
            _ContextFactory = ContextFactory;
        }

        public bool AddCars([FromBody] Admin admin)
        {
            var db = _ContextFactory.CreateDbContext();
            var existingCar = db.Admins.FirstOrDefault(u => u.CarName == admin.CarName);

            if (existingCar != null)
            {
                return false;
            }

            db.Admins.Add(admin);
            db.SaveChanges();

            return true;
        }
        public bool DeleteCars(int Carid)
        {

            var db = _ContextFactory.CreateDbContext();

            var exist= db.Admins.FirstOrDefault(u=>u.Id == Carid);
            if (exist != null) { 
                db.Admins.Remove(exist);
                return true;
            }
            db.SaveChanges();
            return false;
        }

        public List<Admin> GetAllCars()
        {
            var db = _ContextFactory.CreateDbContext();
            return db.Admins.ToList();
        }

        public bool UpdateCars(int Carid,int availability,int price)
        {
            var db = _ContextFactory.CreateDbContext();

            var exist = db.Admins.FirstOrDefault(u => u.Id == Carid);

            if (exist != null) {

                exist.PricePerDay = price;
                exist.Availabilty = availability;
                db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
