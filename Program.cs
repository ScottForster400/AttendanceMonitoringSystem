using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AttendanceMonitoringSystem.Data;
using AttendanceMonitoringSystem.Modules.Security.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.UserManagement.Services;
using System.Text;
using AttendanceMonitoringSystem.Modules.Security.Controllers;
using AttendanceMonitoringSystem.Modules.Security.Services;
using AttendanceMonitoringSystem.Modules.UserManagement.Contracts;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data.Daos;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Data;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Services;
using AttendanceMonitoringSystem.Modules.AttendanceManagement.Controllers;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// builder.Services.AddDbContext<AttendanceDbContext>
//     (options => options.UseNpgsql(builder.Configuration.GetConnectionString(connectionString)));


//Db context

builder.Services.AddDbContext<AttendanceManagementDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


//Identity Framework 
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
.AddEntityFrameworkStores<AttendanceManagementDbContext>();

//Security Module
builder.Services.AddScoped<SecurityService>();
builder.Services.AddScoped<SecurityController>();



//User Management Module
builder.Services.AddScoped<AppUserDao>();
builder.Services.AddScoped<UserManagementService>();
builder.Services.AddScoped<IAppUserContract>(provider => provider.GetRequiredService<UserManagementService>());
builder.Services.AddScoped<AppUserSeeder>();

//Attendance Management Module
builder.Services.AddScoped<SessionDao>();
builder.Services.AddScoped<AttendanceManagementService>();
builder.Services.AddScoped<AttendanceManagementController>();
builder.Services.AddScoped<SessionSeeder>();
builder.Services.AddScoped<AttendanceSeeder>();
builder.Services.AddScoped<TutorSessionSeeder>();


// builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<AttendanceManagementDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath="/Security/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.AccessDeniedPath="/Security/Logins";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();

    using var scope  = app.Services.CreateScope();
    var DbContext = scope.ServiceProvider.GetRequiredService<AttendanceManagementDbContext>();
    DbContext.Database.Migrate();

    var userSeeder = scope.ServiceProvider.GetRequiredService<AppUserSeeder>();
    await userSeeder.SeedAsync();

    var sessionSeeder = scope.ServiceProvider.GetRequiredService<SessionSeeder>();
    await sessionSeeder.SeedAsync();

    var attendanceSeeder = scope.ServiceProvider.GetRequiredService<AttendanceSeeder>();
    await attendanceSeeder.SeedAsync();

    var tutorSessionSeeder = scope.ServiceProvider.GetRequiredService<TutorSessionSeeder>();
    await tutorSessionSeeder.SeedAsync();

    // var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    // if(!await roleManager.RoleExistsAsync(nameof(Roles.Admin)))
    // {
    //     await roleManager.CreateAsync(new IdentityRole(nameof(Roles.Admin)));
    // }
    // if(!await roleManager.RoleExistsAsync(nameof(Roles.Student)))
    // {
    //     await roleManager.CreateAsync(new IdentityRole(nameof(Roles.Student)));
    // }
    // if(!await roleManager.RoleExistsAsync(nameof(Roles.Tutor)))
    // {
    //     await roleManager.CreateAsync(new IdentityRole(nameof(Roles.Tutor)));
    // }

}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
