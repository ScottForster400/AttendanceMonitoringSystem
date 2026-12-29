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
        var result = await _sessionService.LogAttendanceAsync(attendanceCodeFull,User);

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

    public async Task<IActionResult> ViewSession(int sessionId)
    {
        Console.WriteLine(sessionId);
        var result = await _sessionService.GetSessionInfoAsync(sessionId);

        if (!result.IsSuccess)
        {
            @ViewData["ErrorCode"] = result.Error.id;
            @ViewData["ErrorDetails"] = result.Error.description;
            return View("Error");
        }
        Console.WriteLine(result.Value.StudentAttendance[0].attendance.OverideReason + "flurb");
        return View(result.Value);
    }


    //TODO: Change time to update time aswrell as date
    public async Task<IActionResult> OverideAttendance(string userId, int sessionId, AttendanceStatus newStatus, string overideReason)
    {
       
   

        if(userId == "" || sessionId == 0 || overideReason == "")
        {
         
            TempData["ErrorCode"] = Errors.MissingField.id;
            TempData["ErrorDetails"] = Errors.MissingField.description;
            return RedirectToAction("ViewSession",sessionId);
        }

        var result = await _sessionService.OverideAttendanceAsync(userId,sessionId,newStatus,overideReason);
        Console.WriteLine("overideReason" + overideReason);
        if (!result.IsSuccess)
        {
            @ViewData["ErrorCode"] = result.Error.id;
            @ViewData["ErrorDetails"] = result.Error.description;
            return View("Error");
        }

        return RedirectToAction("ViewSession", new{sessionId = sessionId});

    }
    public async Task<IActionResult> StaffDashboard()
    {

        List<int> sessionIds = new List<int>();
        var isCurrent = false;
        List<SessionViewModel> upcomingSessions = new List<SessionViewModel>();
        SessionViewModel nextSession = null;
        List<SessionAttendnaceViewModel> last10Sessions = new List<SessionAttendnaceViewModel>();
        SessionAttendnaceViewModel previousSession = null;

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
                attendanceCode = dashboardSessions.Value[0].AttendanceCode,
                Id = dashboardSessions.Value[0].SessionId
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
        var last10 = await _sessionService.GetLastTenSessionsAsync(sessionIds);

        if (last10.IsSuccess)
        {
            foreach(var session in last10.Value)
            {
                
                if(session.Name == nextSession.Name)
                {
                     previousSession = new SessionAttendnaceViewModel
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
                }
               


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

                var attendance = await _sessionService.GetSessionAttendanceAsync(session.SessionId);
                if (attendance.IsSuccess)
                {
                    foreach(var attendanceDetails in attendance.Value)
                    {
                        switch (attendanceDetails.Status)
                        {
                            case AttendanceStatus.Absent:
                                currentSession.Absent++;
                                if(previousSession != null)
                                {
                                    previousSession.Absent++;
                                }
                                break;
                            
                            case AttendanceStatus.AuthorisedAbsence:
                                currentSession.AuthorisedAbsence++;
                                 if(previousSession != null)
                                {
                                    previousSession.AuthorisedAbsence++;
                                }
                                break;

                            case AttendanceStatus.LateArrival:
                                currentSession.LateArrival++;
                                 if(previousSession != null)
                                {
                                    previousSession.LateArrival++;
                                }
                                break;    
                            
                            case AttendanceStatus.LeftEarly:
                                currentSession.LeftEarly++;
                                if(previousSession != null)
                                {
                                    previousSession.LeftEarly++;
                                }
                                break;
                            
                            case AttendanceStatus.NotRecorded:
                                currentSession.NotRecorded++;
                                if(previousSession != null)
                                {
                                    previousSession.NotRecorded++;
                                }
                                break;

                            case AttendanceStatus.Present:
                                currentSession.Present++;
                                if(previousSession != null)
                                {
                                    previousSession.Present++;
                                }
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
            last10Attendance = last10Sessions,
            previousAttendance = previousSession
            
        });
    }

}