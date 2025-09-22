using Car_Booking.Models;
using Car_Booking.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Car_Booking.Controllers
{

    [ApiController]
    [Route("api/")]

    public class AdminController : Controller
    {

        private readonly IAdminRepository _adminRepository;


        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        [HttpPost("AddCars")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCars([FromBody] Admin addcars)
        {

            var success = _adminRepository.AddCars(addcars);

            return Ok(new { success });
            
        }


        [HttpPut("UpdateCars")]
        [Authorize(Roles ="Admin")]
        public IActionResult UpdateCars([FromBody] Admin updatecars)
        {
            var success = _adminRepository.UpdateCars(updatecars.Id,updatecars.Availabilty,updatecars.PricePerDay);
            
            return Ok(new { success });
        }


        [HttpDelete("DeleteCars")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteCars(int carid )
        {
            var success = _adminRepository.DeleteCars(carid);

            return Ok(new { success });
        }


        [HttpGet("GetAllCars")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllCars()
        {
            var success = _adminRepository.GetAllCars();
            return Ok(new { success });
        }
    }
}
