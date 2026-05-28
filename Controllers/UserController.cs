using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace SecureRoleBasedApp.Controllers;

[Authorize(Roles = "User")]
public class UserController(IDataProtectionProvider dataProtectionProvider) : Controller
{
    private readonly IDataProtector _protector = dataProtectionProvider.CreateProtector("SecureRoleBasedApp.SharedToken");

    public IActionResult Profile(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            try
            {
                ViewBag.GreetingName = _protector.Unprotect(token);
            }
            catch
            {
                ViewBag.GreetingName = "User";
            }
        }

        return View();
    }
}
