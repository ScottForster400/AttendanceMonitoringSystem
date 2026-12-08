using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Controllers;

public class AttendanceManagementController : Controller
{
    private AttendanceManagementService _sessionService;

    public AttendanceManagementController(AttendanceManagementService sessionService)
    {
        _sessionService = sessionService;
    }
    [Authorize]
    [HttpGet]
    public IActionResult LogAttendance()
    {
        
        return View();
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> LogAttendance(AttendanceCodeForm attendanceCode)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }
        Console.WriteLine(attendanceCode.AttendanceNum1);
        string attendanceCodeFull = attendanceCode.AttendanceNum1
        + attendanceCode.AttendanceNum2
        + attendanceCode.AttendanceNum3
        + attendanceCode.AttendanceNum4
        + attendanceCode.AttendanceNum5
        + attendanceCode.AttendanceNum6;
        Console.WriteLine("Attendance Code: " + attendanceCodeFull);
        var result = await _sessionService.LogAttendance(attendanceCodeFull,User);

        if (!result.IsSuccess)
        {
            Console.WriteLine(result.Error.id +" : " + result.Error.description);
            TempData["ErrorCode"] = result.Error.id;
            TempData["ErrorDetails"] = result.Error.description;
            if(result.Error.errorCode == ErrorCode.NotLoggedIn)
            {
                throw new NotImplementedException();
            }
            return RedirectToAction("LogAttendance");
        }
        Console.WriteLine("Success");
        return RedirectToAction("LogAttendance");
        
    }

}