using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtSecureApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult AdminDashboard()
        {
            return Ok(new
            {
                Message = "Welcome Admin. You can access admin protected resources.",
                Username = User.Identity?.Name
            });
        }
    }
}
