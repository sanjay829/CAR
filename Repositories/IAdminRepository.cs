using Car_Booking.Models;
namespace Car_Booking.Repositories
{
    public interface IAdminRepository
    {

        bool AddCars(Admin admin);

        bool UpdateCars(int Carid, int availability, int price);

        bool DeleteCars(int Carid);

        List<Admin> GetAllCars();

    }
}
