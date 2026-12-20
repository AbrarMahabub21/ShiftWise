using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShiftWise.Api.Models;

public class User: IdentityUser
{
    [Required]
    public required string FullName {get; set;}
    public ICollection<Employer> Employers {get; set;} = new List<Employer>();
    public ICollection<Shift> Shifts {get; set;} = new List<Shift>();

}
