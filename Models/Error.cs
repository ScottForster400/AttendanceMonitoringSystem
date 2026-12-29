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
    public static Error AttendaceAlreadyLogged = new("AttendanceAlreadyLogged", ErrorCode.AttendaceAlreadyLogged,"Attendance has already been logged");
    public static Error UserNotFound = new("UserNotFound",ErrorCode.UserNotFound, "User not found");
    public static Error FailedRoleAssign = new("FailedRoleAssign", ErrorCode.FailedRoleAssignment, "Role failed to assign");
    public static Error FailedRoleCreate =new("FailedRoleCreate", ErrorCode.FailedRoleCreation, "Failed to create role");
    public static Error NoAssignedRoles = new("NoAssignedRoles",ErrorCode.NoAssignedRoles,"No roles assigned to user");
    public static Error NoLoggedAttendance = new("NoLoggedAttendance", ErrorCode.NoLoggedAttendance, "No attendance logged for this session");
    public static Error MissingField = new("MissingField",ErrorCode.EmptyField,"One or more fileds are empty");
    public static Error NotAssignedToSession =new("NotAssignedToSession", ErrorCode.NotAssignedToSession, "User not assigned to sesion");
}