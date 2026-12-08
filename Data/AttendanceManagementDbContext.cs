using AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
using AttendanceMonitoringSystem.Modules.UserManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Build.Framework;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMonitoringSystem.Data;

public class AttendanceManagementDbContext : IdentityDbContext<ApplicationUser>
{
    public AttendanceManagementDbContext(DbContextOptions<AttendanceManagementDbContext> options) : base(options){}

    // public DbSet<Session> Sessions {get;set;}
    // public DbSet<ApplicationUser> ApplicationUsers {get;set;}


     public DbSet<Session> Sessions {get;set;}
     public DbSet<Attendance> Attendance {get;set;}
     public DbSet<TutorSession> tutorSessions{get;set;}
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureSessions(builder);
        ConfigureAppUsers(builder);
        ConfigureAttendance(builder);
        ConfigureTutorSessions(builder);
    }

    private static void ConfigureSessions(ModelBuilder builder)
    {
        builder.Entity<Session>(entity=>
        {
            entity.HasKey(session=>session.SessionId);

            entity.Property(session=>session.ClassType)
            .HasConversion<string>()
            .HasMaxLength(30);
        });
    }
    private static void ConfigureAppUsers(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(appUser=>appUser.UnviersityId).IsRequired().HasMaxLength(255);
            entity.Property(appUser=>appUser.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(appUser=>appUser.LastName).IsRequired().HasMaxLength(50);
            entity.Property(appUser=>appUser.CreatedOn).IsRequired();
        });
    }
    private static void ConfigureAttendance(ModelBuilder builder)
    {
        builder.Entity<Attendance>(entity =>{
            entity.HasKey(attendance=>attendance.AttendanceId);

            entity.HasOne(attendance=>attendance.Session)
            .WithMany(session=>session.StudentSessions)
            .HasForeignKey(attendance=>attendance.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(attendance=>attendance.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.Property(attendance=>attendance.Status)
            .HasConversion<string>()
            .HasMaxLength(50);
            entity.Property(attendance=>attendance.OriginalStatus)
            .HasConversion<string>()
            .HasMaxLength(50);
        });
    }
    private static void ConfigureTutorSessions(ModelBuilder builder)
    {
        builder.Entity<TutorSession>(entity =>
        {
            entity.HasKey(tutorSession=>tutorSession.TutorSessionId);

            entity.HasOne(tutorSession=>tutorSession.Session)
            .WithMany(session=>session.TutorSessions)
            .HasForeignKey(tutorSession=> tutorSession.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(tutorSession=>tutorSession.TutorId)
            .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

