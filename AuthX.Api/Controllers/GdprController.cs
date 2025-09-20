using Microsoft.AspNetCore.Mvc;
using AuthX.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuthX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GdprController : ControllerBase
    {
        private readonly AuthXDbContext _db;

        public GdprController(AuthXDbContext db)
        {
            _db = db;
        }

        [HttpGet("export/{userId}")]
        public async Task<IActionResult> ExportUserData(string userId)
        {
            var user = await _db.Users.Include(u => u.Policies).Include(u => u.AuditEvents).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();
            // For demo: serialize user data to JSON
            var data = System.Text.Json.JsonSerializer.Serialize(user);
            return File(System.Text.Encoding.UTF8.GetBytes(data), "application/json", $"user_{userId}_data.json");
        }

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> DeleteUserData(string userId)
        {
            var user = await _db.Users.Include(u => u.AuditEvents).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();
            _db.AuditEvents.RemoveRange(user.AuditEvents);
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
