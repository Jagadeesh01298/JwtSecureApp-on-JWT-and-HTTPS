using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtSecureApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class UserController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult UserDashboard()
        {
            return Ok(new
            {
                Message = "Welcome User. You can access user protected resources.",
                Username = User.Identity?.Name
            });
        }
    }
}
