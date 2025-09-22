using Car_Booking.Models;
using Car_Booking.Models.DTOs;
namespace Car_Booking.Repositories
{
    public interface IUserRepository
    {

        void SignUp(SignUpDto singnupDto);

        Signup? Login(string UEmailId, String UPassword);
    }
}
