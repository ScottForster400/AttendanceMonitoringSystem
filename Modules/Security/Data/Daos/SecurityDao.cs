namespace AttendanceMonitoringSystem.Modules.Security.Data.Daos;

using AttendanceMonitoringSystem.Data;
using AttendanceMonitoringSystem.Models;
using AttendanceMonitoringSystem.Modules.Security.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public class SecurityDao
{
    private AttendanceManagementDbContext _dbContext;
    private RoleManager<IdentityRole> _roleManager;
    public SecurityDao(AttendanceManagementDbContext dbContext, RoleManager<IdentityRole> roleManager)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
    }

    public async Task<Result> addRoleAsync(Roles role)
    {
        Console.WriteLine(role);
        if(! await _roleManager.RoleExistsAsync(nameof(role)))
        {
            var result = await _roleManager.CreateAsync(new IdentityRole(role.ToString()));
            if (!result.Succeeded)
            {
                return Errors.FailedRoleCreate;
            }
            return Result.Success();
        }
        return Errors.FailedRoleCreate;
    }
   
}