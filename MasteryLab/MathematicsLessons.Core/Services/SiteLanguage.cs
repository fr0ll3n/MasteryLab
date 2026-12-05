namespace MathematicsLessons.Core.Services;

public static class SiteLanguage
{
    public const string CookieName = "ml_lang";
    public const string Default = "en";

    public static bool IsBg(string? lang) =>
        string.Equals(lang, "bg", StringComparison.OrdinalIgnoreCase);

    public static string Normalize(string? lang) =>
        IsBg(lang) ? "bg" : "en";

    public static string T(string? lang, string en, string bg) =>
        IsBg(lang) ? bg : en;
}
