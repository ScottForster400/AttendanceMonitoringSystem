namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class AttendanceViewModel
{
    public string Status {get;set;} = string.Empty;
    public string? OriginalStatus {get;set;}
    public string OverideReason {get;set;}= string.Empty;
    public string RegisteredTime {get;set;}= string.Empty;
}