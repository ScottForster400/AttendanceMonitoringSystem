using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
public class TutorSession
{
    [Key]
    [Required]
    public int TutorSessionId {get;set;}
    [Required]
    [MaxLength(255)]
    // [ForeignKey("ApplicationUser")]
    public string TutorId {get;set;} =string.Empty;
    [Required]
    [MaxLength(255)]
    // [ForeignKey("Sessions")]
    public int SessionId {get;set;}

    [NotMapped]
    public Session? Session{get;set;}
}