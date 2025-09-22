using Microsoft.AspNetCore.Mvc;
using Car_Booking.Repositories;
using Car_Booking.Models.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Car_Booking.Controllers
{
    [ApiController]
    [Route("api/")]
    public class SignUpController : Controller
    {
        private readonly IUserRepository _userRepository;


        public SignUpController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("SignUp")]

        public IActionResult Adduser([FromBody] SignUpDto  user)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                    user.MailId, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest("Invalid email format");
            }

            _userRepository.SignUp(user);
            return Ok("User registered successfully");

        }


        //[HttpPost("Login")]
        //public IActionResult Login([FromBody] LoginDto loginDto)
        //{
        //    try
        //    {
        //        var user = _userRepository.Login(loginDto.Email, loginDto.Password);

        //        if (user == null)
        //        {
        //            return Unauthorized("Invalid credentials");
        //        }

        //        return Ok(new
        //        {
        //            Message = "Login successful",
        //            UserName = user.UserName,
        //            Email = user.MailId,
        //            Role = user.Role
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}




        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var user = _userRepository.Login(loginDto.Email, loginDto.Password);

                if (user == null)
                {
                    return Unauthorized("Invalid credentials");
                }

                // Claims
                var claims = new[]
                {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.MailId),
                new Claim(ClaimTypes.Role, user.Role)  // <-- important
            };

                var jwtSettings = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("Jwt");
                var secretKey = jwtSettings["Key"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new
                {
                    Message = "Login successful",
                    Token = tokenString,
                    UserName = user.UserName,
                    Email = user.MailId,
                    Role = user.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


}
}
