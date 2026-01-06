using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Data;

namespace ServiceBooking.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("bookings")]
        public async Task<IActionResult> AllBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Service)
                .Include(b => b.Customer)
                .Include(b => b.Provider)
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("providers")]
        public IActionResult Providers()
        {
            return Ok(_context.Users.Where(u => u.Role == "Provider"));
        }
    }
}
