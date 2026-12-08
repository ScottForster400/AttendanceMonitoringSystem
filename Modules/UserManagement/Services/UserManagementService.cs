using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;
using AttendanceMonitoringSystem.Modules.UserManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace AttendanceMonitoringSystem.Modules.UserManagement.Services;

public class UserManagementService : IAppUserContract
{

    private AppUserDao _userDao;

    public UserManagementService(AppUserDao userDao)
    {
        _userDao = userDao;
    }

  

    public async Task<Result> CheckUserCredentials(string usernameOrEmail, string password)
    {
        Console.WriteLine(usernameOrEmail);
        var result = await _userDao.CheckUserCredentials(usernameOrEmail,password);

        
        return result;
    }
    public async Task Logout()
    {
        await _userDao.Logout();
    }

    public async Task<Result<ApplicationUserInfo>> GetLoggedInUserAysnc(ClaimsPrincipal user){
        var result = await _userDao.GetLoggedInUserAsync(user);
        if (!result.IsSuccess)
        {
            return result.Error;
        }
        return new ApplicationUserInfo
        {
            UserId = result.Value.Id,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Email = result.Value.Email

        };

    }

}