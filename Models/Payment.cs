namespace ServiceBooking.API.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public decimal Amount {  get; set; }
        public string Method { get; set; }//csh, esewa
        public string Status {  get; set; }
        public string? TransactionRef {  get; set; }
        public DateOnly CreatedAt {  get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }
}
