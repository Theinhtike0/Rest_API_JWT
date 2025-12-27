using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProtectedController : ControllerBase
    {
        [HttpGet("data")]
        public IActionResult GetProtectedData()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var username = User.Identity.Name;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Message = "This is protected data!",
                UserId = userId,
                Username = username,
                Role = role,
                Data = new[]
                {
                    new { Id = 1, Name = "Item 1", Value = "Value 1" },
                    new { Id = 2, Name = "Item 2", Value = "Value 2" }
                },
                Timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("admin-data")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminData()
        {
            return Ok(new
            {
                Message = "This is admin-only data!",
                SecretInfo = "Only admins can see this",
                ServerTime = DateTime.UtcNow
            });
        }

        [HttpGet("public-data")]
        [AllowAnonymous]
        public IActionResult GetPublicData()
        {
            return Ok(new
            {
                Message = "This is public data anyone can access",
                Items = new[]
                {
                    "Public Item 1",
                    "Public Item 2",
                    "Public Item 3"
                }
            });
        }
    }
}