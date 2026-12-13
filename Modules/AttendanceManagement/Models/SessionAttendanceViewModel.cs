namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class SessionAttendnaceViewModel
{
    public SessionViewModel Session {get;set;} = new SessionViewModel();
    public int Present {get;set;}
    public int Absent {get;set;}
    public int AuthorisedAbsence {get;set;}
    public int LateArrival {get;set;}
    public int LeftEarly {get;set;}
    public int NotRecorded {get;set;}
}