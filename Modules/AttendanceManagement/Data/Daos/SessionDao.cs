using System.ComponentModel;
using AttendanceMonitoringSystem.Data;
using AttendanceMonitoringSystem.Migrations;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
public class SessionDao
{
    private AttendanceManagementDbContext _dbContext;

    public SessionDao(AttendanceManagementDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    //Fetchs
    public async  Task<Result<List<Session>>> GetSessionsAsync(List<int> sessionIds)
    {
        List<Session> sessions = new List<Session>();

        foreach(var sessionId in sessionIds)
        {
            var result = await _dbContext.Sessions.FirstOrDefaultAsync(s=> s.SessionId == sessionId);
            if (result != null)
            {
                sessions.Add(result);
            }
        }

        if(sessions.Count == 0)
        {
            return Errors.SessionNotFound;
        }

        return sessions;
    }
    public async  Task<Result<List<Session>>> GetActiveSessionsAsync(List<int> sessionIds)
    {
        List<Session> sessions = new List<Session>();

        foreach(var sessionId in sessionIds)
        {
            var result = await _dbContext.Sessions.FirstOrDefaultAsync(s=> s.SessionId == sessionId && s.Active ==true);
            if (result != null)
            {
                sessions.Add(result);
            }
        }

        if(sessions.Count == 0)
        {
            return Errors.SessionNotFound;
        }

        return sessions;
    }
    public async Task<Result<List<Attendance>>> GetStudentAttendanceAsync(string userId)
    {

        var result = await _dbContext.Attendance.AsNoTracking().Where(a=> a.UserId == userId).ToListAsync();
        if(result == null)
        {
            return Errors.NoAssignedSessions;
        }
        return result;
    }
    

    //update
    public async Task<Result> LogAttendanceAsync(string studentId, int sessionId,AttendanceStatus attendanceStatus)
    {
        var result = await _dbContext.Attendance.FirstOrDefaultAsync(a=> a.SessionId==sessionId && a.UserId ==studentId);

        if(result == null)
        {
            return Errors.InvalidCode;
        }
        if(result.Status == AttendanceStatus.NotRecorded)
        {
            result.Status = attendanceStatus;
            result.UpdatedOn = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return Result.Success();
        }
        return Errors.AttendaceAlreadyLogged;

        // else if(result.OriginalStatus == null)
        // {
        //     result.OriginalStatus = result.Status;
        //     result.OverideReason = overrideReason;
        //     result.Status = attendanceStatus;
        //     result.UpdatedOn = DateTime.UtcNow;
        // }
        // else
        // {
        //     result.OverideReason = overrideReason;
        //     result.Status = attendanceStatus;
        //     result.UpdatedOn = DateTime.UtcNow;
        // }

    }



    //Exist Checks
    public async Task<bool> SessionExistsAsync(int sessionId, CancellationToken cancellationToken)
    {
        var result = await _dbContext.Sessions.FirstOrDefaultAsync(s=> s.SessionId == sessionId);
        if(result == null)
        {
            return false;
        }
        return true;
    }
    public async Task<bool> AttendanceExistsAsync(int attendanceId, CancellationToken cancellationToken)
    {
        var result = await _dbContext.Attendance.FirstOrDefaultAsync(a=> a.AttendanceId == attendanceId);
        if(result == null)
        {
            return false;
        }
        return true;
    }
    public async Task<bool> TutorSessionExistsAsync(int TutorSessionId, CancellationToken cancellationToken)
    {
        var result = await _dbContext.tutorSessions.FirstOrDefaultAsync(t=> t.TutorSessionId == TutorSessionId);
        if(result == null)
        {
            return false;
        }
        return true;
    }

    //Create Records
    public async Task CreateSessionAsync(Session session, CancellationToken cancellationToken)
    {
        if(session == null)
        {
            throw new ArgumentNullException();
        }

        await _dbContext.Sessions.AddAsync(session,cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);


    }
    public async Task CreateAttendanceAsync(Attendance attendance, CancellationToken cancellationToken)
    {
        if(attendance == null)
        {
            throw new ArgumentNullException();
        }
        
        await _dbContext.Attendance.AddAsync(attendance,cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);


    }
    public async Task CreateTutorSessionAsync(TutorSession tutorSession, CancellationToken cancellationToken)
    {
        if(tutorSession == null)
        {
            throw new ArgumentNullException();
        }

        await _dbContext.tutorSessions.AddAsync(tutorSession,cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);


    }
}