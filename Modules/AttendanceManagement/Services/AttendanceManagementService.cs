using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Contracts;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Controllers;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using SQLitePCL;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Services;

public class AttendanceManagementService : IAttendanceManagementContract
{
    private SessionDao _sessionDao;
    private IAppUserContract _appUserContract;
    // private AttendanceManagementController _attendanceManagementController;
    public AttendanceManagementService(SessionDao sessionDao, IAppUserContract appUserContract)
    {
        _sessionDao = sessionDao;
        _appUserContract = appUserContract;
        
    }

    public async Task<Result<Session>> LogAttendance(string attendanceCode,ClaimsPrincipal user)
    {
        List<int> sessionIds = new List<int>();
        Session attendedSession = null;
        AttendanceStatus attendanceStatus = AttendanceStatus.NotRecorded;

        //Gets Current Logegd In User
        var loggedInUserResult = await _appUserContract.GetLoggedInUserAysnc(user);
        if (!loggedInUserResult.IsSuccess)
        {
            return loggedInUserResult.Error;
        }
        
        //Gets Sessions assigned to User
        var studentSessions = await _sessionDao.GetStudentAttendanceAsync(loggedInUserResult.Value.UserId);
        if (!studentSessions.IsSuccess)
        {
            return Errors.InvalidCode;
        }

        //Adds assigned user session Id's to list
        foreach(var session in studentSessions.Value)
        {
            sessionIds.Add(session.SessionId);
        }
        
        //Gets details of sessions assigned to user
        var sessions = await _sessionDao.GetActiveSessionsAsync(sessionIds);
        if (!sessions.IsSuccess)
        {
            return Errors.InvalidCode;
        }

        //Checks if attendance code matches with any of assigned session codes
        foreach(var session in sessions.Value)
        {
            if(session.AttendanceCode == attendanceCode)
            {
                attendedSession = session;
            }
        }

        //Validates if session is valid
        if(attendedSession == null)
        {
            return Errors.InvalidCode;
        }
        else if(attendedSession.StartDate > DateTime.UtcNow || attendedSession.EndDate< DateTime.UtcNow || attendedSession.Active == false)
        {
            return Errors.InvalidCode;
        }

        var timeDiff = DateTime.Now - attendedSession.StartDate;
        Console.WriteLine(timeDiff.Minutes);
        //Sets correct attendnace statsus
        if(timeDiff.Minutes>15 || timeDiff.Hours>0 || timeDiff.Days>0)
        {
            attendanceStatus = AttendanceStatus.LateArrival;
        }
        else
        {
            attendanceStatus = AttendanceStatus.Present;
        }

        
        var result = await _sessionDao.LogAttendanceAsync(loggedInUserResult.Value.UserId,attendedSession.SessionId,attendanceStatus);
        if (!result.IsSuccess)
        {
            return result.Error;
        }

        return attendedSession;
    }
    
    

    //Login
    // public void DashboardRedirect(List<string> roles)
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
    //         throw new NotImplementedException();
    //     }
    //     else if (roles.Contains("Student"))
    //     {
    //         return Redirect()
    //     }
    //     else if(isStaff == true)
    //     {
    //         throw new NotImplementedException();
    //     }
    //     else
    //     {
    //         throw new Exception("Unauthorized Access");
    //     }
        
    // }
}