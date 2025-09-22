namespace Car_Booking.Models
{
    public class Signup
    {

        public int Id { get; set; }
        public required string UserName { get; set; }
        public required string MailId { get; set; }
        public required string Password { get; set; }
        public string Role { get; set; } = "User"; // default role
    }
}
