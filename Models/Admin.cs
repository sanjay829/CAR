namespace Car_Booking.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public required string CarName { get; set; }
        public required int Availabilty { get; set; }
        public required int PricePerDay { get; set; }
    }
}
