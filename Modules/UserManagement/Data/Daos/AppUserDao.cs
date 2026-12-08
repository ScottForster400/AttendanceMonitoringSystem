using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMonitoringSystem.Modules.UserManagement.Data.Daos;

public class AppUserDao
{
    private UserManager<ApplicationUser> _userManager;
    private SignInManager<ApplicationUser> _signInManager;


    //fetch
    public async Task<Result<ApplicationUser>> GetLoggedInUserAsync(ClaimsPrincipal user)
    {
        var result = await _userManager.GetUserAsync(user);

        if (result == null)
        {
            return Errors.NotLoggedIn;
        }
        return result;
    }




    public AppUserDao(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public async Task<Result> CheckUserCredentials(string username, string password)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u=> u.UserName == username);

        if(user == null)
        {
            return Errors.IncorrectDetails;
        }
        var result = await _signInManager.PasswordSignInAsync(user,password,true,true);
        if (!result.Succeeded)
        {
            return Errors.IncorrectDetails;
        }

        

        return Result.Success();
    }

    public async Task Logout()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<bool> UserExists(string UserId)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u=> u.Id == UserId);

        if(user == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public async Task<Result> CreateUser(ApplicationUser applicationUser, string password)
    {
        var result = await _userManager.CreateAsync(applicationUser,password);

        if (!result.Succeeded)
        {
            return Errors.FailedUserCreation;
        }
        return Result.Success();
        
    }
}