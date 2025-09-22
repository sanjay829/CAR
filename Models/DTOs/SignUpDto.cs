namespace Car_Booking.Models.DTOs
{
    public class SignUpDto
    {
            public required string UserName { get; set; } = string.Empty;  // Add Name
            public required string MailId { get; set; } = string.Empty;
            public required string Password { get; set; } = string.Empty;
    }
}
