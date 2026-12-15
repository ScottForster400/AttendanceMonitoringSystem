namespace AttendanceMonitoringSystem.Modules.UserManagement.Models;
public class ApplicationUserInfo
{
    public string UserId {get;set;} = string.Empty;
    public string FirstName {get;set;} = string.Empty;
    public string LastName {get;set;} = string.Empty;
    public string Email {get;set;} = string.Empty;
    public string UniveristyId {get;set;} = string.Empty;
    public string FullName  => FirstName +" " + LastName;
}