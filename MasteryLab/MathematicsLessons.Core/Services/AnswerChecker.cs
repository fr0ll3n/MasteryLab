namespace MathematicsLessons.Core.Services;

/// Grades short student answers (lesson form + practice page).
public static class AnswerChecker
{
    private const string PracticeSentinel = "practice";

    public static bool IsCorrect(string? solution, string? given)
    {
        var expectedRaw = solution ?? "";
        var actualRaw = given ?? "";

        var expected = Normalize(expectedRaw);
        var actual = Normalize(actualRaw);

        if (expected.Length == 0) return false;
        if (expected == PracticeSentinel) return true;
        if (actual.Length == 0) return false;

        // Alternates in solution: "1/2|0.5|0,5"
        var variants = expected.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Normalize)
            .Where(p => p.Length > 0)
            .ToList();
        if (variants.Count == 0) variants.Add(expected);

        foreach (var exp in variants)
        {
            if (actual == exp) return true;
            if (IsYes(exp) && IsYes(actual)) return true;
            if (TryNumber(exp, out var e) && TryNumber(actual, out var a) && Math.Abs(e - a) < 0.001)
                return true;
            // light contains only if expected is longer than 2 chars (avoid "1" matching "10")
            if (exp.Length >= 2 && actual.Contains(exp, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    private static bool IsYes(string s) =>
        s is "yes" or "y" or "да" or "da" or "true" or "1" or "ok" or "вярно";

    public static string Normalize(string? value)
    {
        var s = (value ?? string.Empty).Trim().ToLowerInvariant();
        // unicode minus / dashes -> ASCII hyphen
        s = s.Replace('\u2212', '-').Replace('\u2013', '-').Replace('\u2014', '-');
        s = s.Replace(" ", "");
        s = s.Replace(",", ".");
        // strip common units / words
        foreach (var w in new[] { "" +
            "EUR.", "EUR", "cm", "см", "m", "м", "кг", "kg", "°", "градуса", "градуси" })
            s = s.Replace(w, "");
        return s;
    }

    private static bool TryNumber(string s, out double n)
    {
        n = 0;
        if (string.IsNullOrEmpty(s)) return false;
        if (s.Contains('/'))
        {
            var parts = s.Split('/');
            if (parts.Length == 2
                && double.TryParse(parts[0], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var a)
                && double.TryParse(parts[1], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var b)
                && Math.Abs(b) > 1e-12)
            {
                n = a / b;
                return true;
            }
            return false;
        }
        return double.TryParse(s, System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out n);
    }
}
