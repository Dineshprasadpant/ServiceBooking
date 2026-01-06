using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Data;
using ServiceBooking.API.DTO;
using ServiceBooking.API.Models;
using System.Security.Claims;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : Controller
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles ="Customer")]
        [HttpPost]
        public async Task<IActionResult> CreatePayment(PaymentDto dto)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            var booking = await _context.Bookings
            .Include(b => b.Service)
            .FirstOrDefaultAsync(b => b.Id == dto.BookingId
                                   && b.CustomerId == userId);

            if (booking == null)
                return BadRequest("Invalid booking");

            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.Service.Price,
                Method = dto.Method,
                Status = dto.Method == "Cash" ? "Paid" : "Pending"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return Ok(payment);
        }
    }
}
