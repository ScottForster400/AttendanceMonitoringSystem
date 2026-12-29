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

  




    //Login & Logout
    public async Task<Result> CheckUserCredentialsAsync(string usernameOrEmail, string password)
    {
        Console.WriteLine(usernameOrEmail);
        var result = await _userDao.CheckUserCredentialsAsync(usernameOrEmail,password);

        if (!result.IsSuccess)
        {
            return Errors.IncorrectDetails;
        }

        
        return result;
    }
    public async Task LogoutAsync()
    {
        await _userDao.LogoutAsync();
    }



    //Fetch User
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

    public async Task<Result<ApplicationUserInfo>> GetUserAsync(string userId)
    {
        var user = await _userDao.GetUserAsync(userId);
        if (!user.IsSuccess)
        {
            return user.Error;
        }

        return new ApplicationUserInfo
        {
           UserId = user.Value.Id,
           FirstName = user.Value.FirstName,
           LastName = user.Value.LastName,
           Email = user.Value.Email,
           UniveristyId = user.Value.UserName

        };
    }

    //Roles
    public async Task<Result> AssignRoleAsync(string roleName, string userId)
    {
        var user = await _userDao.GetUserAsync(userId);
        if (!user.IsSuccess)
        {
            return user;
        }
        var result =await _userDao.AssignRoleAsync(roleName,user.Value);
        return result;
    }
    public async Task<Result<List<string>>> GetLoggedInUserRolesAsync(ClaimsPrincipal user)
    {
        var loggedInUser = await _userDao.GetLoggedInUserAsync(user);
        if (!loggedInUser.IsSuccess)
        {
            return loggedInUser.Error;
        }
        var roles = await _userDao.GetRolesAsync(loggedInUser.Value);
        
        return roles;
    }

}