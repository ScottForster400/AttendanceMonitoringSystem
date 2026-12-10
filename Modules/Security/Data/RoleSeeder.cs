using AttendanceMonitoringSystem.Migrations;
using AttendanceMonitoringSystem.Modules.Security.Data.Daos;
using AttendanceMonitoringSystem.Modules.Security.Models;
using AttendanceMonitoringSystem.Modules.Security.Services;
using Microsoft.CodeAnalysis.CSharp;

public class RoleSeeder
{
    private SecurityDao _securityDao;
    private SecurityService _securityService;

    private string[] userIdsStudent = {"STU3729830","STU3729831","STU3724736"};
    private string[] userIdsStaff = {"STF3728364","STF3726320"};

    public RoleSeeder(SecurityDao securityDao, SecurityService securityService)
    {
        _securityDao = securityDao;
        _securityService = securityService;
    }
    
    public async Task SeedAsync()
    {
        await AddRoleIfMissingAync(Roles.Admin);
        await AddRoleIfMissingAync(Roles.AcademicAdviser);
        await AddRoleIfMissingAync(Roles.CourseLeader);
        await AddRoleIfMissingAync(Roles.ModuleLeader);
        await AddRoleIfMissingAync(Roles.Student);
        await AddRoleIfMissingAync(Roles.Tutor);
        
    }

    public async Task AddRoleIfMissingAync(Roles role)
    {
       var resultRole = await _securityDao.addRoleAsync(role);
        if (!resultRole.IsSuccess)
        {
            return;
        }

        switch (role)
        {
            case Roles.Student:
                foreach(var id in userIdsStudent)
                {
                    var resultAssigned = await _securityService.AssignRoleAsync(role,id);
                }
                break;
            case Roles.Tutor:
                foreach(var id in userIdsStaff)
                {
                    var resultAssigned = await _securityService.AssignRoleAsync(role,id);
                }
                break;
            case Roles.Admin:
                Console.WriteLine("dhbdhdsbfkhdbsfkhbdsfkhbdsfkhbsdkhfbdskhfbskhdbfkhsdbfkjdsbfkjds");
                var result =await _securityService.AssignRoleAsync(role,"AD3834");
                break;
            default:
                break;
        }
      
    }
}