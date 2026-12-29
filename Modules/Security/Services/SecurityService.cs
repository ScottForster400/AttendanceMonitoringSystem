using System.Runtime.CompilerServices;
using AspNetCoreGeneratedDocument;
using AttendanceMonitoringSystem.Models;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;
using AttendanceMonitoringSystem.Modules.Security.Models;
using AttendanceMonitoringSystem.Modules.Security.Data.Daos;
using System.Security.Claims;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;


namespace AttendanceMonitoringSystem.Modules.Security.Services;

public class SecurityService
{

    private IAppUserContract _appUserContract;
    private SecurityDao _securityDao;
    private IAttendanceManagementContract _attendanceManagementContract;

    public SecurityService(IAppUserContract appUserLookup, SecurityDao securityDao, IAttendanceManagementContract attendanceManagementContract)
    {
        _appUserContract = appUserLookup;
        _securityDao = securityDao;
        _attendanceManagementContract =attendanceManagementContract;
    }


    //Roles
    public async Task<Result> AssignRoleAsync(Roles role,string userId)
    {
        var result =await _appUserContract.AssignRoleAsync(role.ToString(),userId);
        return result;
    }


    //Login & Logout
    public async Task<Result> LoginAsync(string usernameOrEmail, string password)
    {
        Console.WriteLine(usernameOrEmail);
        Console.WriteLine(password);
        return await _appUserContract.CheckUserCredentialsAsync(usernameOrEmail,password);

    }

    public async void LogoutAsync()
    {
        await _appUserContract.LogoutAsync();
    }

    public async Task<Result<List<string>>> GetLoggedInUserRolesAsync (ClaimsPrincipal user)
    {
       
        var roles = await _appUserContract.GetLoggedInUserRolesAsync(user);
        return roles;

    }
    // public async Task<Result<string>> DashboardRedirect(List<string> roles)
    // {
    //     string[] staffRoles = ["Tutor","ModuleLeader","CourseLeader","AcademicAdvisor"];
    //     bool isStaff = false;
    //     foreach(var role in staffRoles)
    //     {
    //         if (roles.Contains(role))
    //         {
    //             isStaff =true;
    //         }
    //     }
    //     if (roles.Contains("Admin"))
    //     {
    //         return "Admin";
    //     }
    //     else if (roles.Contains("Student"))
    //     {
    //         return "Student";
    //     }
    //     else if(isStaff == true)
    //     {
    //         return "Staff";
    //     }
    //     else
    //     {
    //         return Errors.NoAssignedRoles;
    //     }
    // }
}