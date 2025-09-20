using Microsoft.AspNetCore.Mvc;
using AuthX.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuthX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly AuthXDbContext _db;

        public AuditController(AuthXDbContext db)
        {
            _db = db;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserAuditEvents(string userId)
        {
            var events = await _db.AuditEvents.Where(e => e.UserId == userId).ToListAsync();
            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> LogEvent([FromBody] AuditEvent auditEvent)
        {
            _db.AuditEvents.Add(auditEvent);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
