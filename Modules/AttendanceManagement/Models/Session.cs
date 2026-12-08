using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;

public class Session
{
    [Key]
    [MaxLength(255)]
    public int SessionId {get; set;}
    [Required]
    [MaxLength(255)]
    public string ModuleId {get;set;} = string.Empty;
    [Required]
    [MaxLength(255)]
    public string Name {get;set;} = string.Empty;
    [Required]
    public DateTime StartDate {get;set;} = DateTime.UtcNow;
    [Required]
    public DateTime EndDate {get;set;} = DateTime.UtcNow.AddHours(1);
    [Required]
    [MaxLength(255)]
    public ClassType ClassType {get;set;} = ClassType.Lecture;
    [MaxLength(6)]
    public string? AttendanceCode {get;set;}
    [Required]
    public bool Active {get;set;} = false;
    [Required]
    public DateTime CreatedOn {get;set;} = DateTime.UtcNow;
    
    public DateTime? UpdatedOn {get;set;}
    [NotMapped]
    public List<Attendance>? StudentSessions {get;set;}
    [NotMapped]
    public List<TutorSession>? TutorSessions {get;set;}
}