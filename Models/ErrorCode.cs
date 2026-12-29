namespace AttendanceMonitoringSystem.Models;

public enum ErrorCode
{
    IncorrectDetails,
    FailedUserCreation,
    StudentNotFound,
    SessionNotFound,
    InvalidCode,
    NotLoggedIn,
    NoAssignedSessions,
    AttendaceAlreadyLogged,
    UserNotFound,
    FailedRoleAssignment,
    FailedRoleCreation,
    NoAssignedRoles,
    NoLoggedAttendance,
    EmptyField,
    NotAssignedToSession
}