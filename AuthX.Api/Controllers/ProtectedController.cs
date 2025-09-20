using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AuthX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProtectedController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-area")]
        public IActionResult AdminArea()
        {
            return Ok("Welcome, Admin!");
        }

        [Authorize(Policy = "CanExport")]
        [HttpGet("export")]
        public IActionResult Export()
        {
            return Ok("Export permitted.");
        }

        [Authorize]
        [HttpGet("user-area")]
        public IActionResult UserArea()
        {
            return Ok("Welcome, authenticated user!");
        }
    }
}
