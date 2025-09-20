using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AuthX.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuthX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly AuthXDbContext _db;

        public PoliciesController(AuthXDbContext db)
        {
            _db = db;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignPolicy([FromBody] AssignPolicyRequest request)
        {
            var user = await _db.Users.Include(u => u.Policies).FirstOrDefaultAsync(u => u.Id == request.UserId);
            var policy = await _db.Policies.FirstOrDefaultAsync(p => p.Name == request.PolicyName);
            if (user == null || policy == null) return NotFound();
            user.Policies.Add(policy);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("remove")]
        public async Task<IActionResult> RemovePolicy([FromBody] AssignPolicyRequest request)
        {
            var user = await _db.Users.Include(u => u.Policies).FirstOrDefaultAsync(u => u.Id == request.UserId);
            var policy = await _db.Policies.FirstOrDefaultAsync(p => p.Name == request.PolicyName);
            if (user == null || policy == null) return NotFound();
            user.Policies.Remove(policy);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPolicies(string userId)
        {
            var user = await _db.Users.Include(u => u.Policies).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();
            return Ok(user.Policies);
        }
    }

    public class AssignPolicyRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string PolicyName { get; set; } = string.Empty;
    }
}
