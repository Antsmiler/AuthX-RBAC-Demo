using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace AuthX.Domain
{
	public class ApplicationUser : IdentityUser<string>
	{
		public ICollection<ApplicationRole> Roles { get; set; } = new List<ApplicationRole>();
		public ICollection<ApplicationPolicy> Policies { get; set; } = new List<ApplicationPolicy>();
		public ICollection<AuditEvent> AuditEvents { get; set; } = new List<AuditEvent>();
	}

	public class ApplicationRole : IdentityRole<string>
	{
		public ICollection<ApplicationPolicy> Policies { get; set; } = new List<ApplicationPolicy>();
	}

	public class ApplicationPolicy
	{
		public Guid Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
	}

	public class AuditEvent
	{
		public Guid Id { get; set; }
		public string EventType { get; set; } = string.Empty;
		public string? Details { get; set; }
		public DateTime Timestamp { get; set; } = DateTime.UtcNow;
		public string? UserId { get; set; }
	}
}
