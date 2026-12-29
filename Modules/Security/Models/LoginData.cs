namespace AttendanceMonitoringSystem.Modules.Security.Models;

public class LoginData
{
    public string UsernameOrEmail {get;set;} = string.Empty;
    public string Password {get;set;} = string.Empty;
}