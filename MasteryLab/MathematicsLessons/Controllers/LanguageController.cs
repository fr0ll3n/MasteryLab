using MathematicsLessons.Core.Services;
using MathematicsLessons.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MathematicsLessons.Controllers;

public class LanguageController : Controller
{
    private readonly UserManager<User> _users;

    public LanguageController(UserManager<User> users) => _users = users;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Set(string lang, string? returnUrl = null)
    {
        lang = SiteLanguage.Normalize(lang);
        Response.Cookies.Append(SiteLanguage.CookieName, lang, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            Path = "/"
        });

        if (User.Identity?.IsAuthenticated == true)
        {
            var me = await _users.GetUserAsync(User);
            if (me != null)
            {
                me.PreferredLanguage = lang;
                await _users.UpdateAsync(me);
            }
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
