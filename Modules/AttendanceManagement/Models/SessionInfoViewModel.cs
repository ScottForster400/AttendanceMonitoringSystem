namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
public class SessionInfoViewModel
{
    public SessionAttendnaceViewModel SessionInfo {get;set;} = null;
    public List<StudentAttendanceViewModel> StudentAttendance {get;set;} = new List<StudentAttendanceViewModel>();
}