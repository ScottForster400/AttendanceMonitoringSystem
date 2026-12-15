

using AttendanceMonitoringSystem.Modules.UserManagement.Models;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class StudentAttendanceViewModel()
{
    public ApplicationUserInfo Student {get;set;} = null;
    public AttendanceViewModel attendance {get;set;} = null;
}