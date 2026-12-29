using AttendanceMonitoringSystem.Modules.Security.Services;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using AttendanceMonitoringSystem.Modules.Security.Models;

namespace AttendanceMonitoringSystem.Modules.Security.Controllers;

public class SecurityController : Controller{

    private SecurityService _securityService;

    public SecurityController(SecurityService securityService)
    {
        _securityService = securityService;
    }


    
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("DashboardRedirect");
        }

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(LoginData loginData)
    {
        Console.WriteLine("Fuck");
        Console.WriteLine("Name" + loginData.UsernameOrEmail);
        Console.WriteLine("Password" + loginData.Password);
        var result = await _securityService.LoginAsync(loginData.UsernameOrEmail,loginData.Password);

        if(!result.IsSuccess)
        {
            Console.WriteLine("Incorrect:" + result.Error.id);
            TempData["ErrorCode"] = result.Error.id;
            TempData["ErrorDetails"] = result.Error.description;
            return View("Login");
        }

        return RedirectToAction("DashboardRedirect");
        
    
    }

    [Authorize]
    public IActionResult TestLogout()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        _securityService.LogoutAsync();

        return RedirectToAction("Login");
    }

    public async Task<IActionResult> DashboardRedirect()
    {
        string[] staffRoles = ["Tutor","ModuleLeader","CourseLeader","AcademicAdvisor"];
        bool isStaff = false;

         var roles = await _securityService.GetLoggedInUserRolesAsync(User);

        if (!roles.IsSuccess)
        {
            @ViewData["ErrorCode"] = roles.Error.id;
            @ViewData["ErrorDetails"] = roles.Error.description;
            return View("Error");
        }

        foreach(var role in staffRoles)
        {
            if (roles.Value.Contains(role))
            {
                isStaff =true;
            }
        }
        if (roles.Value.Contains("Admin"))
        {
            @ViewData["ErrorCode"] = Errors.NotLoggedIn.id;
            @ViewData["ErrorDetails"] = Errors.NotLoggedIn.description;
            return View("Error",Errors.NotLoggedIn);
        }
        else if (roles.Value.Contains("Student"))
        {
            return Redirect("/AttendanceManagement/LogAttendance");
        }
        else if(isStaff == true)
        {
            return Redirect("/AttendanceManagement/StaffDashboard");
        }
        else
        {
            @ViewData["ErrorCode"] = roles.Error.id;
            @ViewData["ErrorDetails"] = roles.Error.description;
            return View("Error");
        }
    }
}