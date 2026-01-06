using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceBooking.API.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public()
        {
            return Ok("This is public");
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("You are authenticated 🔐");
        }

        [Authorize(Roles = "Provider")]
        [HttpGet("provider")]
        public IActionResult ProviderOnly()
        {
            return Ok("Provider access granted 🛠️");
        }
    }
}
