using System.ComponentModel.DataAnnotations;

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