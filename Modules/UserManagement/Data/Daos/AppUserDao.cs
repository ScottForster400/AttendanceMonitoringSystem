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

    public AppUserDao(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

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

    public async Task<Result<ApplicationUser>> GetUserAsync(string userId)
    {
        var result = await _userManager.FindByIdAsync(userId);

        if (result == null)
        {
            return Errors.UserNotFound;
        }
        return result;
    }
    

    //Login & Logout
    public async Task<Result> CheckUserCredentialsAsync(string usernameOrEmail, string password)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u=> u.UserName == usernameOrEmail|| u.Email == usernameOrEmail );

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

    public async Task LogoutAsync()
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

    //Create
    public async Task<Result> CreateUserAsync(ApplicationUser applicationUser, string password)
    {
        var result = await _userManager.CreateAsync(applicationUser,password);

        if (!result.Succeeded)
        {
            return Errors.FailedUserCreation;
        }
        return Result.Success();
        
    }
    public async Task<Result> AssignRoleAsync(string roleName, ApplicationUser user)
    {
        var roleResult =await _userManager.AddToRoleAsync(user,roleName);
        if(!roleResult.Succeeded)
        {
            return Errors.FailedRoleAssign;
        }
        return Result.Success();

    }
    public async Task<Result<List<string>>> GetRolesAsync(ApplicationUser applicationUser)
    {
        var roles = await _userManager.GetRolesAsync(applicationUser);
        if(roles == null)
        {
            return Errors.NoAssignedRoles;
        }
        return roles.ToList();
    }
}