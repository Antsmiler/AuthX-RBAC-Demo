using System.Threading.Tasks;
using System.Collections.Generic;
using AuthX.Domain;

namespace AuthX.Application
{
	public interface IAuthService
	{
		Task<ApplicationUser?> RegisterAsync(string email, string password);
		Task<ApplicationUser?> LoginAsync(string email, string password);
		Task<ApplicationUser?> ExternalLoginAsync(string provider, string externalToken);
		Task LogoutAsync(string userId);
	}

	public interface IRoleService
	{
		Task AssignRoleAsync(string userId, string roleName);
		Task RemoveRoleAsync(string userId, string roleName);
		Task<ICollection<ApplicationRole>> GetRolesAsync(string userId);
	}

	public interface IPolicyService
	{
		Task AssignPolicyAsync(string userId, string policyName);
		Task RemovePolicyAsync(string userId, string policyName);
		Task<ICollection<ApplicationPolicy>> GetPoliciesAsync(string userId);
	}

	public interface IAuditService
	{
		Task LogEventAsync(AuditEvent auditEvent);
		Task<ICollection<AuditEvent>> GetEventsAsync(string userId);
	}

	public interface IGdprService
	{
		Task<string> ExportUserDataAsync(string userId);
		Task DeleteUserDataAsync(string userId);
	}
}
