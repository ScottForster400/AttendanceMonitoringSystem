using System.ComponentModel.DataAnnotations;
namespace AttendanceMonitoringSystem.Modules.AttendanceManagement.Models;
public class AttendanceCodeForm
{
    [Required]
    [MaxLength(1)]
    [RegularExpression("[0-9]")]
    public string AttendanceNum1 {get;set;} = string.Empty;
    [Required]
    [MaxLength(1)]
    [RegularExpression("[0-9]")]
    public string AttendanceNum2 {get;set;} = string.Empty;
    [Required]
    [MaxLength(1)]
    [RegularExpression("[0-9]")]
    public string AttendanceNum3 {get;set;} = string.Empty;
    [Required]
    [MaxLength(1)]
    [RegularExpression("[0-9]")]
    public string AttendanceNum4 {get;set;} = string.Empty;
    [Required]
    [MaxLength(1)]
    [RegularExpression("[0-9]")]
    public string AttendanceNum5 {get;set;} = string.Empty;
    [Required]
   [MaxLength(1)]
   [RegularExpression("[0-9]")]
    public string AttendanceNum6 {get;set;} = string.Empty;
    
}