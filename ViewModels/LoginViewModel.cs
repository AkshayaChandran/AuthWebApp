using System;
using System.ComponentModel.DataAnnotations;

namespace AuthWebApp.ViewModels;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember Me")]
    public bool RememberMe { get; set; }
}