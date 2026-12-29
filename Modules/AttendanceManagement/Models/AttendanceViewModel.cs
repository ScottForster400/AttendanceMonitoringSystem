namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class AttendanceViewModel
{
    public AttendanceStausRec Status {get;set;}
    public AttendanceStausRec? OriginalStatus {get;set;}
    public string OverideReason {get;set;}= string.Empty;
    public string RegisteredTime {get;set;}= string.Empty;
}