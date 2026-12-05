using MathematicsLessons.Core.Services;
using MathematicsLessons.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MathematicsLessons.Filters;

public class LanguageFilter : IActionFilter
{
    private readonly UserManager<User> _users;

    public LanguageFilter(UserManager<User> users) => _users = users;

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var lang = SiteLanguage.Default;
        if (http.Request.Cookies.TryGetValue(SiteLanguage.CookieName, out var c))
            lang = SiteLanguage.Normalize(c);

        if (http.User.Identity?.IsAuthenticated == true)
        {
            var u = _users.GetUserAsync(http.User).GetAwaiter().GetResult();
            if (u != null && !string.IsNullOrEmpty(u.PreferredLanguage))
                lang = SiteLanguage.Normalize(u.PreferredLanguage);
        }

        if (context.Controller is Controller controller)
        {
            controller.ViewBag.Lang = lang;
            controller.ViewBag.T = (Func<string, string, string>)((en, bg) => SiteLanguage.T(lang, en, bg));
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
