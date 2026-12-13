using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Controllers;

public class AttendanceManagementController : Controller
{
    private AttendanceManagementService _sessionService;

    public AttendanceManagementController(AttendanceManagementService sessionService)
    {
        _sessionService = sessionService;
    }
    [Authorize(Roles ="Admin,Student")]
    [HttpGet]
    public IActionResult LogAttendance()
    {
        
        return View();
    }
    [Authorize(Roles ="Admin,Student")]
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
            @TempData["ErrorCode"] = result.Error.id;
            @TempData["ErrorDetails"] = result.Error.description;
            return RedirectToAction("LogAttendance");
        }

        Console.WriteLine("Success");
        return RedirectToAction("SuccessfulAttendance", new SessionViewModel{
            Name = result.Value.Name,
            ClassType = result.Value.ClassType.ToString(),
            Date = result.Value.StartDate.ToString("dd/MM/yyyy"),
            SessionStart = result.Value.StartDate.ToString("HH:mm"),
            SessionEnd = result.Value.EndDate.ToString("HH:mm")
        });
        
    }
    public IActionResult SuccessfulAttendance(SessionViewModel session)
    {
        return View(session);
    }

    public async Task<IActionResult> StaffDashboard()
    {

        List<int> sessionIds = new List<int>();
        var isCurrent = false;
        List<SessionViewModel> upcomingSessions = new List<SessionViewModel>();
        SessionViewModel nextSession = null;
        List<SessionAttendnaceViewModel> last10Sessions = new List<SessionAttendnaceViewModel>();

        //*Get Users Sessions
        var staffSessions = await _sessionService.GetTutorSessionsAsync(User);
        if (!staffSessions.IsSuccess)
        {
            return View(new TutorDashboardViewModel());
        }

        foreach(var session in staffSessions.Value)
        {
            sessionIds.Add(session.SessionId);
        }


        //*Upcoming Sessions
        var dashboardSessions = await _sessionService.GetDashboardSessionAsync(sessionIds);

        if (dashboardSessions.IsSuccess)
        {
            if (dashboardSessions.Value[0].StartDate < DateTime.UtcNow)
            {
                isCurrent = true;
            }

            nextSession = new SessionViewModel
            {
                Name = dashboardSessions.Value[0].Name,
                ClassType = dashboardSessions.Value[0].ClassType.ToString(),
                Date = dashboardSessions.Value[0].StartDate.ToString("dd/MM/yyyy"),
                SessionStart = dashboardSessions.Value[0].StartDate.ToString("HH:mm"),
                SessionEnd = dashboardSessions.Value[0].EndDate.ToString("HH:mm"),
                attendanceCode = dashboardSessions.Value[0].AttendanceCode
            };

            for(int i =1; i < dashboardSessions.Value.Count; i++)
            {
                upcomingSessions.Add(new SessionViewModel
                {
                    Name = dashboardSessions.Value[i].Name,
                    ClassType = dashboardSessions.Value[i].ClassType.ToString(),
                    Date = dashboardSessions.Value[i].StartDate.ToString("dd/MM/yyyy"),
                    SessionStart = dashboardSessions.Value[i].StartDate.ToString("HH:mm"),
                    SessionEnd = dashboardSessions.Value[i].EndDate.ToString("HH:mm")
                });
            }
        }

        //*Last 10 Sessions
        var last10 = await _sessionService.GetLast10Sessions(sessionIds);

        if (last10.IsSuccess)
        {
            foreach(var session in last10.Value)
            {
                var currentSession = new SessionAttendnaceViewModel
                {
                    Session = new SessionViewModel
                    {
                        Name = session.Name,
                        ClassType = session.ClassType.ToString(),
                        Date = session.StartDate.ToString("dd/MM/yyyy"),
                        SessionStart = session.StartDate.ToString("HH:mm"),
                        SessionEnd = session.EndDate.ToString("HH:mm"),
                        attendanceCode = session.AttendanceCode
                    }
                };

                var attendance = await _sessionService.GetSessionAttendance(session.SessionId);
                if (attendance.IsSuccess)
                {
                    foreach(var attendanceDetails in attendance.Value)
                    {
                        switch (attendanceDetails.Status)
                        {
                            case AttendanceStatus.Absent:
                                currentSession.Absent++;
                                break;
                            
                            case AttendanceStatus.AuthorisedAbsence:
                                currentSession.AuthorisedAbsence++;
                                break;

                            case AttendanceStatus.LateArrival:
                                currentSession.LateArrival++;
                                break;    
                            
                            case AttendanceStatus.LeftEarly:
                                currentSession.LeftEarly++;
                                break;
                            
                            case AttendanceStatus.NotRecorded:
                                currentSession.NotRecorded++;
                                break;

                            case AttendanceStatus.Present:
                                currentSession.Present++;
                                break;
                        }
                    }

                    last10Sessions.Add(currentSession);
                }
            }
        }




        return View(new TutorDashboardViewModel
        {
            NextSession = nextSession,
            UpcomingSessions = upcomingSessions,
            isCurrent = isCurrent,
            last10Attendance = last10Sessions
        });
    }

}