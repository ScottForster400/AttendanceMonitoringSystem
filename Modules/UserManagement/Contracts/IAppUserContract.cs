using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;

namespace AttendanceMonitoringSystem.Modules.UserManagement.Contracts;

public interface IAppUserContract
{
    Task<Result> CheckUserCredentials(string usernameOrEmail, string password);
    Task Logout();

    Task<Result<ApplicationUserInfo>> GetLoggedInUserAysnc(ClaimsPrincipal user);
    Task<Result> AssignRoleAsync(string roleName, string userId);
    Task<Result<List<String>>> GetLoggedInUserRoles(ClaimsPrincipal user);
    Task<Result<ApplicationUserInfo>> GetUserAsync(string userId);
}