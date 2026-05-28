using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SecureRoleBasedApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(UserManager<IdentityUser> userManager, IDataProtectionProvider dataProtectionProvider) : Controller
{
    private readonly IDataProtector _protector = dataProtectionProvider.CreateProtector("SecureRoleBasedApp.SharedToken");

    public IActionResult Dashboard(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            try
            {
                ViewBag.GreetingName = _protector.Unprotect(token);
            }
            catch
            {
                ViewBag.GreetingName = "Admin";
            }
        }

        return View(userManager.Users.ToList());
    }
}
