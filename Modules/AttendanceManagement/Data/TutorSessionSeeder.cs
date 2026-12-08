using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class TutorSessionSeeder
{
    private SessionDao _sessionDao;

    public TutorSessionSeeder(SessionDao sessionDao)
    {
        _sessionDao = sessionDao;
    }

     public async Task SeedAsync()
    {
      
        //Botany
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 1,
            TutorId = "STF3726320",
            SessionId = 1,

        }, new CancellationToken());
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 2,
            TutorId = "STF3726320",
            SessionId = 2,

        }, new CancellationToken());
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 3,
            TutorId = "STF3726320",
            SessionId = 3,

        }, new CancellationToken());

    

        //Synth:101
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 4,
            TutorId = "STF3728364",
            SessionId = 4,

        }, new CancellationToken());
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 5,
            TutorId = "STF3728364",
            SessionId = 5,

        }, new CancellationToken());


        //Test Session
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 6,
            TutorId = "STF3728364",
            SessionId = 6,

        }, new CancellationToken());
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 7,
            TutorId = "STF3726320",
            SessionId = 6,

        }, new CancellationToken());
       
        //Woodworking
        await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 8,
            TutorId = "STF3726320",
            SessionId = 7,

        }, new CancellationToken());
         await AddTutorSessionIfMissing(new TutorSession
        {
            TutorSessionId = 9,
            TutorId = "STF3728364",
            SessionId = 7,

        }, new CancellationToken());

       

    }

    public async Task AddTutorSessionIfMissing(TutorSession tutorSession, CancellationToken cancellationToken)
    {
        var found = await _sessionDao.TutorSessionExistsAsync(tutorSession.TutorSessionId, cancellationToken);

        if (!found)
        {
            await _sessionDao.CreateTutorSessionAsync(tutorSession, new CancellationToken());
        }    
        
    }
}