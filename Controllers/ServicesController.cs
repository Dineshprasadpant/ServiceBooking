using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Data;
using ServiceBooking.API.DTO;
using ServiceBooking.API.Models;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("api/services")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        // PUBLIC
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var services = await _context.Services
                .Include(x => x.Category)
                .ToListAsync();

            return Ok(services);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _context.Services
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                return NotFound($"Service with ID {id} not found");
            }

            return Ok(service);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Search query cannot be empty");
            }

            var services = await _context.Services
                .Include(x => x.Category)
                .Where(x => x.Name.Contains(q))
                .ToListAsync();

            return Ok(services);
        }

        // ADMIN ONLY
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(ServiceDto dto)
        {
            var service = new Service
            {
                Name = dto.Name,
                Price = dto.Price,
                DurationMinutes = dto.DurationMinutes,
                CategoryId = dto.CategoryId
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return Ok(service);
        }
    }
}
