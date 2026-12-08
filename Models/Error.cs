namespace AttendanceMonitoringSystem.Models;
public record Error(string id, ErrorCode errorCode, string description);


public static class Errors
{
    public static Error IncorrectDetails = new("IncorrectDetails", ErrorCode.IncorrectDetails, "Incorrect Username or Password");
    public static Error FailedUserCreation = new("FailedUserCreation", ErrorCode.FailedUserCreation, "Use creation Failed: Please contact site administartor");
    public static Error StudentNotFound = new("StudentNotFound", ErrorCode.StudentNotFound, "Student not found in system");
    public static Error SessionNotFound = new("SessionNotFound", ErrorCode.SessionNotFound, "Session not found in system");
    public static Error InvalidCode = new("InvalidCode", ErrorCode.InvalidCode,"Inputed code is not valid");
    public static Error NotLoggedIn = new("NotLoggedIn", ErrorCode.NotLoggedIn,"You are not logged in your seesion may have expired.");
    public static Error NoAssignedSessions = new("NoAssignedSessions", ErrorCode.NoAssignedSessions, "User has no sessions assigned");

}