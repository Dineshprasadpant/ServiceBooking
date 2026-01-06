namespace ServiceBooking.API.DTO
{
    public class BookingDto
    {
        public int ServiceId { get; set; }
        public int? ProviderId { get; set; }
        public string? Notes { get; set; }
        public DateOnly ServiceDate { get; set; }
        public string TimeSlot { get; set; }

    }

}
