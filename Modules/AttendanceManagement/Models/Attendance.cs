using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Humanizer;
using Npgsql.Replication;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class Attendance
{
    // [Key]
    [Required]
    public int AttendanceId {get;set;}
   
    [Required]
    // [ForeignKey("ApplicationUser")]
    public string UserId {get;set;} =string.Empty;
   
    [Required]
    // [ForeignKey("Session")]
    public int SessionId {get;set;}
   
    [Required]
    public AttendanceStatus Status{get;set;} = AttendanceStatus.NotRecorded;
   
    public AttendanceStatus? OriginalStatus{get;set;} 
    
    [MaxLength(255)]
    public string? OverideReason {get;set;}
    
    public DateTime CreatedOn {get;set;} = DateTime.UtcNow;

    public DateTime? UpdatedOn {get;set;}

    [NotMapped]
    public Session? Session {get;set;}



    
}