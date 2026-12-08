using System.Security.Claims;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;
using SQLitePCL;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Services;

public class AttendanceManagementService
{
    private SessionDao _sessionDao;
    private IAppUserContract _appUserContract;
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
        // Console.WriteLine()
        //Sets correct attendnace statsus
        if(timeDiff.Minutes>15)
        {
            attendanceStatus = AttendanceStatus.LateArrival;
        }
        else
        {
            attendanceStatus = AttendanceStatus.Present;
        }

        //TODO: Attendance Code Logic
        await _sessionDao.LogAttendanceAsync(loggedInUserResult.Value.UserId,attendedSession.SessionId,attendanceStatus,null); 
        

        return attendedSession;
    }
    
}