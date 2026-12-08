using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace AttendanceMonitoringSystem.Modules.UserManagement.Models;

public class ApplicationUser : IdentityUser
{
    
    [Required]
    [MaxLength(255)]
    public string UnviersityId {get;set;} = string.Empty;

    [Required]
    [MaxLength(50)]
    public string FirstName {get;set;} = string.Empty;
    [Required]
    [MaxLength(50)]
    public string LastName = string.Empty;
    [Required]
    public DateTime CreatedOn {get;set;} = DateTime.Now.ToUniversalTime();
    public DateTime? UpdatedOn {get;set;}

}