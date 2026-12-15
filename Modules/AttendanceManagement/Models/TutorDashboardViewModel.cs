namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class TutorDashboardViewModel
{
    public SessionViewModel NextSession {get;set;} = null;

    public List<SessionViewModel> UpcomingSessions {get;set;} = new List<SessionViewModel>();

    public List<SessionAttendnaceViewModel> last10Attendance = new List<SessionAttendnaceViewModel>();
    
    public SessionAttendnaceViewModel previousAttendance = null;
    public bool isCurrent {get;set;} = false;
}