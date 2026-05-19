using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtSecureApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SecureController : ControllerBase
    {
        [HttpGet("user")]
        public IActionResult GetSecureData()
        {
            return Ok(new
            {
                Message = "You are authenticated and can access this protected endpoint.",
                Username = User.Identity?.Name
            });
        }
    }
}
