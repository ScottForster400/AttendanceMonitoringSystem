using System.Runtime.CompilerServices;
using AspNetCoreGeneratedDocument;
using AttendanceMonitoringSystem.Models;
using Microsoft.AspNetCore.Mvc;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;


namespace AttendanceMonitoringSystem.Modules.Security.Services;

public class SecurityService
{

    private IAppUserContract _appUserContract;

    public SecurityService(IAppUserContract appUserLookup)
    {
        _appUserContract = appUserLookup;
    }

    public async Task<Result> Login(string usernameOrEmail, string password)
    {
        Console.WriteLine(usernameOrEmail);
        return await _appUserContract.CheckUserCredentials(usernameOrEmail,password);

    }

    public async Task Logout()
    {
        await _appUserContract.Logout();
    }
}