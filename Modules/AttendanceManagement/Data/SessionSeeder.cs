using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Data;
public class SessionSeeder
{

    private SessionDao _sessionDao;

    public SessionSeeder(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

     public async Task SeedAsync()
    {
        Random rnd = new Random();
        

        await AddSessionIfMissing(new Session
        {
            SessionId = 1,
            ModuleId = "BOT456328",
            Name = "Botany",
            ClassType = ClassType.Lecture,
        });
         await AddSessionIfMissing(new Session
        {
            SessionId =2,
            ModuleId = "BOT456328",
            Name = "Botany",
            ClassType = ClassType.Lecture,
            StartDate = DateTime.UtcNow.AddDays(7),
            EndDate= DateTime.UtcNow.AddDays(7).AddHours(1)
        });
        await AddSessionIfMissing(new Session
        {
            SessionId = 3,
            ModuleId = "BOT456328",
            Name = "Botany",
            ClassType = ClassType.Lab,
            StartDate = DateTime.UtcNow.AddDays(2).AddHours(3),
            EndDate = DateTime.UtcNow.AddDays(2).AddHours(5),
        });
        await AddSessionIfMissing(new Session
        {
            SessionId = 4,
            ModuleId = "SYN739572",
            Name = "Synthesis: 101",
            ClassType = ClassType.Lab,
            StartDate = DateTime.UtcNow.AddHours(3),
            EndDate = DateTime.UtcNow.AddHours(5),
        });
        await AddSessionIfMissing(new Session
        {
            SessionId =5,
            ModuleId = "SYN739572",
            Name = "Synthesis: 101",
            ClassType = ClassType.Lecture,
            StartDate = DateTime.UtcNow.AddDays(3),
            EndDate = DateTime.UtcNow.AddDays(3).AddHours(1),
        });
        await AddSessionIfMissing(new Session
        {
            SessionId =6,
            ModuleId = "SYN739572",
            Name = "Test Session",
            ClassType = ClassType.Lecture,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(1000),
        });
        await AddSessionIfMissing(new Session
        {
            SessionId = 7,
            ModuleId = "WOO279315",
            Name = "Woodworking",
            ClassType = ClassType.Lab,
            StartDate = new DateTime(2026,11,8,9,0,0).ToUniversalTime(),
            EndDate = new DateTime(2026,11,8,10,0,0).ToUniversalTime()
        });

    }

    public async Task AddSessionIfMissing(Session session)
    {
        var found = await _sessionDao.SessionExistsAsync(session.SessionId, new CancellationToken());
        Console.WriteLine(found);
        Console.WriteLine(session.SessionId);
        if (!found)
        {
            await _sessionDao.CreateSessionAsync(session, new CancellationToken());
        }    
        
    }
}
