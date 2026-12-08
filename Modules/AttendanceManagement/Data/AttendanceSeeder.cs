using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Data;
public class AttendanceSeeder
{

    private SessionDao _sessionDao;

    public AttendanceSeeder(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

     public async Task SeedAsync()
    {
        Random rnd = new Random();
        //Botany
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 1,
            UserId = "STU3729830",
            SessionId = 1,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 2,
            UserId = "STU3729830",
            SessionId = 2,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 3,
            UserId = "STU3729830",
            SessionId = 3,

        }, new CancellationToken());

        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 4,
            UserId = "STU3729831",
            SessionId = 1,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 5,
            UserId = "STU3729831",
            SessionId = 2,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 6,
            UserId = "STU3729831",
            SessionId = 3,

        }, new CancellationToken());
        

        //Synth:101
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 7,
            UserId = "STU3724736",
            SessionId = 4,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 8,
            UserId = "STU3724736",
            SessionId = 5,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 9,
            UserId = "STU3729831",
            SessionId = 4,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 10,
            UserId = "STU3729831",
            SessionId = 5,

        }, new CancellationToken());


        //Test Session
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 11,
            UserId = "STU3729830",
            SessionId = 6,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 12,
            UserId = "STU3729831",
            SessionId = 6,

        }, new CancellationToken());
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 13,
            UserId = "STU3724736",
            SessionId = 6,

        }, new CancellationToken());

        //Woodworking
        await AddAttendanceIfMissing(new Attendance
        {
            AttendanceId = 14,
            UserId = "STU3729830",
            SessionId = 7,

        }, new CancellationToken());

       

    }

    public async Task AddAttendanceIfMissing(Attendance attendance, CancellationToken cancellationToken)
    {
        var found = await _sessionDao.AttendanceExistsAsync(attendance.AttendanceId, cancellationToken);

        if (!found)
        {
            await _sessionDao.CreateAttendanceAsync(attendance, new CancellationToken());
        }    
        
    }
}
