using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShiftWise.Api.Models;

public class User: IdentityUser
{
    [Required]
    public required string FullName {get; set;}
}
