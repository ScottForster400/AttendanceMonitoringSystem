using System.Net.Http.Headers;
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

    public async Task<Result<Session>> LogAttendanceAsync(string attendanceCode,ClaimsPrincipal user)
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
        var sessions = await _sessionDao.GetDashboardSessionsAsync(sessionIds);

        if (!sessions.IsSuccess)
        {
            return sessions.Error;
        }
        
        
        return sessions;

    }

    public async Task<Result<List<Session>>> GetLastTenSessionsAsync(List<int> sessionIds)
    {
        var last10 = await _sessionDao.GetLastTenSessionsAsync(sessionIds);

       return last10;
    }

    public async Task<Result<List<Attendance>>> GetSessionAttendanceAsync(int sessionId)
    {
        return await _sessionDao.GetSessionAttendanceAsync(sessionId);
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
        var staffSessions = await _sessionDao.GetTutorSessionsAsync(loggedInUser.Value.UserId);

        if (!staffSessions.IsSuccess)
        {
            return staffSessions.Error;
        }
        return staffSessions;
    }

    public async Task<Result<SessionInfoViewModel>> GetSessionInfoAsync (int sessionId){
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
                attendanceCode = session.Value.AttendanceCode,
                Id = session.Value.SessionId

            }
        };

        var attendance = await _sessionDao.GetSessionAttendanceAsync(sessionId);

        if (attendance.IsSuccess)
        {
            foreach(var entry in attendance.Value)
            {
                AttendanceStausRec attendanceStatus = null;
                 AttendanceStausRec originalStatus = AttendanceStatuses.None;
                

                 switch (entry.OriginalStatus)
                {
                    case AttendanceStatus.Absent:
                        
                        originalStatus = AttendanceStatuses.Absent;
                        break;
                    
                    case AttendanceStatus.AuthorisedAbsence:
                       
                        originalStatus = AttendanceStatuses.AuthorisedAbsence;
                        break;

                    case AttendanceStatus.LateArrival:
                         
                        originalStatus = AttendanceStatuses.LateArrival;
                        break;    
                    
                    case AttendanceStatus.LeftEarly:
                       
                        originalStatus = AttendanceStatuses.LeftEarly;
                        break;
                    
                    case AttendanceStatus.NotRecorded:
                        
                        originalStatus = AttendanceStatuses.NotRecorded;
                        break;

                    case AttendanceStatus.Present:
                       
                       originalStatus = AttendanceStatuses.Present;
                        break;
                }
            
                switch (entry.Status)
                {
                    case AttendanceStatus.Absent:
                        currentSession.Absent++;
                        attendanceStatus = AttendanceStatuses.Absent;
                        break;
                    
                    case AttendanceStatus.AuthorisedAbsence:
                        currentSession.AuthorisedAbsence++;
                        attendanceStatus = AttendanceStatuses.AuthorisedAbsence;
                        break;

                    case AttendanceStatus.LateArrival:
                        currentSession.LateArrival++; 
                        attendanceStatus = AttendanceStatuses.LateArrival;
                        break;    
                    
                    case AttendanceStatus.LeftEarly:
                        currentSession.LeftEarly++;
                        attendanceStatus = AttendanceStatuses.LeftEarly;
                        break;
                    
                    case AttendanceStatus.NotRecorded:
                        currentSession.NotRecorded++;
                        attendanceStatus = AttendanceStatuses.NotRecorded;
                        break;

                    case AttendanceStatus.Present:
                        currentSession.Present++;
                        attendanceStatus = AttendanceStatuses.Present;
                        break;
                }
                  var user = await _appUserContract.GetUserAsync(entry.UserId);
                if (user.IsSuccess)
                {
                    Console.WriteLine(Enum.GetName(entry.Status));
                    studentAttendances.Add(new StudentAttendanceViewModel
                    {
                        
                        Student = user.Value,
                        attendance = new AttendanceViewModel
                        {
                         Status = attendanceStatus,
                         OriginalStatus = originalStatus,
                         OverideReason = entry.OverideReason,
                         RegisteredTime = entry.CreatedOn.ToString("HH:mm")

                        }
                    });
                }
            }
        }

        return new SessionInfoViewModel
        {
            SessionInfo = currentSession,
            StudentAttendance = studentAttendances
        };

    }

    public async Task<Result> OverideAttendanceAsync(string userId, int sessionId, AttendanceStatus newStatus, string overrideReason)
    {
        var result = await _sessionDao.OverideAttendanceAsync(userId,sessionId,newStatus,overrideReason);

        return result;
    }
    



    
}