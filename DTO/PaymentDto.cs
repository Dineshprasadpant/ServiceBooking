namespace ServiceBooking.API.DTO
{
    public class PaymentDto
    {
        public int BookingId { get; set; }
        public string Method { get; set; } // Cash / Online
    }

}
