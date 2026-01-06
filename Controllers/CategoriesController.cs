using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Data;
using ServiceBooking.API.DTO;
using ServiceBooking.API.Helper;
using ServiceBooking.API.Models;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("api/Categories")]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{categoryName}")]
        public async Task<IActionResult> GetServicesByCategoryName(string categoryName)
        {
            var services = await _context.Services
                .Include(s => s.Category)
                .Where(s => s.Category.Name.ToLower() == categoryName.ToLower())
                .ToListAsync();

            return Ok(services);
        }
        // PUBLIC
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Categories.ToListAsync());
        }

        // ADMIN ONLY
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto dto)
        {
            var category = new Category { Name = dto.Name, Icon=dto.Icon };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }
    }
}
