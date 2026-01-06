namespace ServiceBooking.API.DTO
{
    public class ServiceDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public int CategoryId { get; set; }
    }

}
