using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceBooking.API.Data;
using ServiceBooking.API.DTO;
using ServiceBooking.API.Helper;
using ServiceBooking.API.Models;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [EnableCors("AllowReactApp")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext context, JwtTokenGenerator jwtTokenGenerator, ILogger<AuthController> logger)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                _logger.LogInformation("Registration attempt for email: {Email}", dto.Email);

                // Check if email already exists
                if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                    return BadRequest(new { message = "Email already registered" });

                var user = new User
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Role = dto.Role,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User registered successfully: {Email}", dto.Email);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", dto.Email);
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                _logger.LogInformation("Login attempt for email: {Email}", dto.Email);

                // Add CORS headers manually (just in case)
                HttpContext.Response.Headers.Append("Access-Control-Allow-Origin", "http://localhost:3000");

                if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                    return BadRequest(new { message = "Email and password are required" });

                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Email == dto.Email);

                if (user == null)
                {
                    _logger.LogWarning("Login failed: User not found for email: {Email}", dto.Email);
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    _logger.LogWarning("Login failed: Invalid password for email: {Email}", dto.Email);
                    return Unauthorized(new { message = "Invalid email or password" });
                }

                var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email, user.Role);

                _logger.LogInformation("Login successful for email: {Email}", dto.Email);

                return Ok(new
                {
                    token,
                    user = new
                    {
                        user.Id,
                        user.Email,
                        user.FullName,
                        user.Role
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", dto.Email);
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }

        }
        [HttpOptions("login")]
        [HttpOptions("register")]
        public IActionResult Options()
        {
            HttpContext.Response.Headers.Append("Access-Control-Allow-Origin", "http://localhost:3000");
            HttpContext.Response.Headers.Append("Access-Control-Allow-Methods", "POST, OPTIONS");
            HttpContext.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization, Accept");
            HttpContext.Response.Headers.Append("Access-Control-Max-Age", "86400");
            return Ok();
        }
    }

}
