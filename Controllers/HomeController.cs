using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Models;

namespace AttendanceMonitoringSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return Redirect("/Security/Login");
    }

    public IActionResult Privacy()
    {
        return Redirect("/Security/Login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(Error error)
    {
        Console.WriteLine("aaaaaaaahahhhhhhh");
        @ViewData["ErrorCode"] = error.id;
        @ViewData["ErrorDetails"] = error.description;
        return View();
    }
}
