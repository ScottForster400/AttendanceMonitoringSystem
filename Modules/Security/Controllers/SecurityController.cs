using AttendanceMonitoringSystem.Modules.Security.Services;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;

namespace AttendanceMonitoringSystem.Modules.Security.Controllers;

public class SecurityController : Controller{

    private SecurityService _securityService;

    public SecurityController(SecurityService securityService)
    {
        _securityService = securityService;
    }

    public IActionResult Index()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(string usernameOrEmail, string password)
    {
        Console.WriteLine("Name" + usernameOrEmail);
        Console.WriteLine("Password" + password);
        var result = await _securityService.Login(usernameOrEmail,password);

        if(!result.IsSuccess)
        {
            Console.WriteLine("Incorrect");
            ViewData["ErrorMessage"] = result.Error.id + " : " + result.Error.description;
            return View("Login");
        }

        Console.WriteLine("Logged");

        return RedirectToAction("TestLogout");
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
        await _securityService.Logout();

        return RedirectToAction("Login");
    }

    public void DashboardRedirect()
    {
        // User.Identity.GetUserId();
    }
}