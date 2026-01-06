namespace ServiceBooking.API.Models
{
    public class ProviderAvailability
    {
        public int Id { get; set; }

        public int ProviderId { get; set; }
        public User Provider { get; set; }

        public DateOnly AvailableDate { get; set; }
        public string TimeSlot { get; set; } // Morning / Afternoon / Evening
    }

}
