using AttendanceMonitoringSystem.Modules.UserManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity;

public class AppUserSeeder
{
    private AppUserDao _userDao;

    public AppUserSeeder(AppUserDao userDao)
    {
        _userDao = userDao;
    }

    public async Task SeedAsync()
    {
        string password = "Password!1";
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "STU3729830",
            FirstName = "Graham",
            LastName = "Grahamson",
            Email = "Graham@test.com",
            UserName = "c3045271"
        }, password);
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "STU3729831",
            FirstName = "Sarah",
            LastName = "Stevens",
            Email = "Sarah@test.com",
            UserName = "c3045334"
        }, password);
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "STU3724736",
            FirstName = "Francis",
            LastName = "Gesepi",
            Email = "Francis@test.com",
            UserName = "c3074937"
        }, password);
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "STF3728364",
            FirstName = "Piere",
            LastName = "Cough",
            Email = "Michael@test.com",
            UserName = "c3038482"
        }, password);
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "STF3726320",
            FirstName = "Marco",
            LastName = "White",
            Email = "Marco@test.com",
            UserName = "c3033572"
        }, password);
        await AddUserIfMissingAsync(new ApplicationUser
        {
            Id = "AD3834",
            FirstName = "Admin",
            LastName = "Admin",
            Email = "Admin@test.com",
            UserName = "admin123"
        }, password);
    }

    public async Task AddUserIfMissingAsync(ApplicationUser applicationUser, string password)
    {
        var found = await _userDao.UserExists(applicationUser.Id);
        // Console.WriteLine(found);
        if(!found)
        {
            var result = await _userDao.CreateUserAsync(applicationUser,password);
        }
        
    }
}