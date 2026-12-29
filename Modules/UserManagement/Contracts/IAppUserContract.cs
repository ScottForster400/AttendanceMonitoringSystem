using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;

namespace AttendanceMonitoringSystem.Modules.UserManagement.Contracts;

public interface IAppUserContract
{
    Task<Result> CheckUserCredentialsAsync(string usernameOrEmail, string password);
    Task LogoutAsync();

    Task<Result<ApplicationUserInfo>> GetLoggedInUserAysnc(ClaimsPrincipal user);
    Task<Result> AssignRoleAsync(string roleName, string userId);
    Task<Result<List<String>>> GetLoggedInUserRolesAsync(ClaimsPrincipal user);
    Task<Result<ApplicationUserInfo>> GetUserAsync(string userId);
}