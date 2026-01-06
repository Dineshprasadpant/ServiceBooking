namespace ServiceBooking.API.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // Who booked
        public int CustomerId { get; set; }
        public User Customer { get; set; }

        // Service booked
        public int ServiceId { get; set; }
        public Service Service { get; set; }

        // Optional: Assigned provider
        public int? ProviderId { get; set; }
        public User Provider { get; set; }

        // Booking status
        public string Status { get; set; } = "Pending";

        public DateTime BookingDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }

        public DateOnly ServiceDate { get; set; }
        public string TimeSlot { get; set; } 

    }

}
