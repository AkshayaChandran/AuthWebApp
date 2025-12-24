using System;
using Microsoft.AspNetCore.Identity;

namespace AuthWebApp.Models;

public class ApplicationUser : IdentityUser
{
    [PersonalData]
    public string? FirstName { get; set; }
    [PersonalData]
    public string? LastName { get; set;}
    [PersonalData]
    public DateTime? DateOfBirth { get; set;}

    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set;}

}
