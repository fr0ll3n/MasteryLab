using MathematicsLessons.Core.Services;
using MathematicsLessons.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace MathematicsLessons.Middleware;

public class LanguageMiddleware
{
    private readonly RequestDelegate _next;
    public LanguageMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, UserManager<User> users)
    {
        var lang = SiteLanguage.Default;
        if (context.Request.Cookies.TryGetValue(SiteLanguage.CookieName, out var c))
            lang = SiteLanguage.Normalize(c);

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var u = await users.GetUserAsync(context.User);
            if (u != null && !string.IsNullOrEmpty(u.PreferredLanguage))
                lang = SiteLanguage.Normalize(u.PreferredLanguage);
        }

        context.Items[SiteLanguage.CookieName] = lang;
        await _next(context);
    }
}
