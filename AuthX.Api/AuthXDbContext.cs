// ...existing code...
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AuthX.Domain;

namespace AuthX.Api
{
    public class AuthXDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
    public AuthXDbContext(DbContextOptions<AuthXDbContext> options) : base(options) { }

    public DbSet<ApplicationPolicy> Policies { get; set; } = null!;
    public DbSet<AuditEvent> AuditEvents { get; set; } = null!;
    }
}
