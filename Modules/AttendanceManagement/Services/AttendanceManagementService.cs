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
    
    public async Task<Result<List<Session>>> GetDashboardSessionAsync(List<int> sessionIds)
    {
        var sessions = await _sessionDao.GetDashboardSessions(sessionIds);

        if (!sessions.IsSuccess)
        {
            return sessions.Error;
        }
        
        
        return sessions;

    }

    public async Task<Result<List<Session>>> GetLast10Sessions(List<int> sessionIds)
    {
        var last10 = await _sessionDao.GetLastTenSessionsAsync(sessionIds);

       return last10;
    }

    public async Task<Result<List<Attendance>>> GetSessionAttendance(int sessionId)
    {
        return await _sessionDao.GetSessionAttendance(sessionId);
    }

    public async Task<Result<List<TutorSession>>> GetTutorSessionsAsync(ClaimsPrincipal user)
    {
        

        //Gets Logged In User
        var loggedInUser = await _appUserContract.GetLoggedInUserAysnc(user);
        if (!loggedInUser.IsSuccess)
        {
            return loggedInUser.Error;
        }

        //Gets Sessions assigned to staf
        var staffSessions = await _sessionDao.GetTutorSessions(loggedInUser.Value.UserId);

        if (!staffSessions.IsSuccess)
        {
            return staffSessions.Error;
        }
        return staffSessions;
    }

    public async Task<Result<SessionInfoViewModel>> GetSessionInfo (int sessionId){
        List<StudentAttendanceViewModel> studentAttendances = new List<StudentAttendanceViewModel>();
        SessionAttendnaceViewModel currentSession = null;

        var session =await _sessionDao.GetSessionAsync(sessionId);

        if (!session.IsSuccess)
        {
            return session.Error;
        }
      
        currentSession = new SessionAttendnaceViewModel
        {
            Session = new SessionViewModel
            {
                Name = session.Value.Name,
                ClassType = session.Value.ClassType.ToString(),
                Date = session.Value.StartDate.ToString("dd/MM/yyyy"),
                SessionStart = session.Value.StartDate.ToString("HH:mm"),
                SessionEnd = session.Value.EndDate.ToString("HH:mm"),
                attendanceCode = session.Value.AttendanceCode

            }
        };

        var attendance = await _sessionDao.GetSessionAttendance(sessionId);

        if (attendance.IsSuccess)
        {
            foreach(var entry in attendance.Value)
            {
                var user = await _appUserContract.GetUserAsync(entry.UserId);
                if (user.IsSuccess)
                {
                    Console.WriteLine(Enum.GetName(entry.Status));
                    studentAttendances.Add(new StudentAttendanceViewModel
                    {
                        
                        Student = user.Value,
                        attendance = new AttendanceViewModel
                        {
                         Status = Enum.GetName(entry.Status),
                         OriginalStatus = entry.OriginalStatus.ToString(),
                         OverideReason = entry.OverideReason,
                         RegisteredTime = entry.CreatedOn.ToString("HH:mm")

                        }
                    });
                }

                switch (entry.Status)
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
        }

        return new SessionInfoViewModel
        {
            SessionInfo = currentSession,
            StudentAttendance = studentAttendances
        };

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