using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceBooking.API.Data;
using ServiceBooking.API.DTO;
using ServiceBooking.API.Models;
using System.Security.Claims;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("api/availability")]
    public class AvailabilityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AvailabilityController(AppDbContext context)
        {
            _context = context;
        }

        // PROVIDER ONLY
        [Authorize(Roles = "Provider")]
        [HttpPost]
        public async Task<IActionResult> AddAvailability(AvailabilityDto dto)
        {
            int providerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            var availability = new ProviderAvailability
            {
                ProviderId = providerId,
                AvailableDate = dto.AvailableDate,
                TimeSlot = dto.TimeSlot
            };

            _context.ProviderAvailabilities.Add(availability);
            await _context.SaveChangesAsync();

            return Ok(availability);
        }
    }
}
