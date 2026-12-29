using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

public enum AttendanceStatus
{
    [Display(Name = "Present")]
    Present,
    [Display(Name = "Absent")]
    Absent,
    [Display(Name = "Authroised Absence")]
    AuthorisedAbsence,
    [Display(Name = "Late Arrival")]
    LateArrival,
    [Display(Name = "Left Early")]
    LeftEarly,
    [Display(Name ="Not Recorded")]
    NotRecorded
}

public record AttendanceStausRec(AttendanceStatus attendanceStatus, string displayValue);

public static class AttendanceStatuses
{
    public static AttendanceStausRec Present = new(AttendanceStatus.Present,"Present");
    public static AttendanceStausRec Absent = new(AttendanceStatus.Absent,"Absent");
    public static AttendanceStausRec AuthorisedAbsence = new(AttendanceStatus.AuthorisedAbsence,"Authroised Absence");
    public static AttendanceStausRec LateArrival = new(AttendanceStatus.LateArrival,"Late Arrival");
    public static AttendanceStausRec LeftEarly =new(AttendanceStatus.LeftEarly,"Left Early");
    public static AttendanceStausRec NotRecorded = new(AttendanceStatus.NotRecorded,"Not Recorded");
    public static AttendanceStausRec None = new(AttendanceStatus.NotRecorded,"");
}