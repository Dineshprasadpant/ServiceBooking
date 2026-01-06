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
    [Route("api/bookings")]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _context;
        public BookingsController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles ="Customer")]
        [HttpPost]
        public async Task<IActionResult> CreateBooking(BookingDto dto)
        {
            bool isAvailable = _context.ProviderAvailabilities.Any(a =>
                a.ProviderId == dto.ProviderId &&
                a.AvailableDate == dto.ServiceDate &&
                a.TimeSlot == dto.TimeSlot
            );

            if (!isAvailable)
                return BadRequest("Provider not available for selected slot");

            if (dto.ServiceDate < DateOnly.FromDateTime(DateTime.Today))
                return BadRequest("Service date must be future");

            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
              );
            var booking = new Booking
            {
                CustomerId = userId,
                ServiceId = dto.ServiceId,
                ProviderId = dto.ProviderId,
                Notes = dto.Notes,
                TimeSlot=dto.TimeSlot,
                Status = "pending"
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return Ok(booking);
        }

        [Authorize(Roles = "Customer,Provider")]
        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
              );
            var role = User.FindFirst("role")?.Value;

            IQueryable<Booking> query = _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Customer)
                .Include(b => b.Provider);

            if (role == "Customer")
                query = query.Where(b => b.CustomerId == userId);
            else if (role == "Provider")
                query = query.Where(b => b.ProviderId == userId);

            var bookings = await query.ToListAsync();
            return Ok(bookings);
        }

        [Authorize(Roles = "Provider,Admin")]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatusDto dto)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound("Booking not found");

            booking.Status = dto.Status;
            await _context.SaveChangesAsync();
            return Ok(booking);
        }
    }
}
