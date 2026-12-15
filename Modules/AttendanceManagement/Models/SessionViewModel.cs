using Microsoft.AspNetCore.SignalR;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class SessionViewModel
{
    public int? Id {get;set;}
    public string Name {get;set;} = string.Empty;
    public string ClassType {get;set;} = string.Empty;
    public string Date {get;set;} = string.Empty;
    public string SessionStart {get;set;} = string.Empty;
    public string SessionEnd {get;set;} = string.Empty;
    public string? attendanceCode {get;set;}
}