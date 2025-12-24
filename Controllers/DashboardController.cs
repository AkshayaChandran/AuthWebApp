using System;
using AuthWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuthWebApp.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewBag.UserName = user?.FirstName ?? user?.UserName;
        ViewBag.Email = user?.Email;
        ViewBag.CreatedAt = user?.CreatedAt.ToString("dd/MM/yyyy");
        ViewBag.LastLoginAt = user?.LastLoginAt?.ToString("dd/MM/yyyy HH:mm") ;
        return View(user);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult AdminPanel()
    {
        return View();
    }

    [Authorize(Roles = "User,Admin")]
    public IActionResult UserProfile()
    {
        return View();
    }
}
