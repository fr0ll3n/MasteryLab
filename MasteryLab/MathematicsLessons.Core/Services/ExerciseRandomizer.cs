using System.Security.Cryptography;
using System.Text.Json;

namespace MathematicsLessons.Core.Services;

public sealed class RuntimeExercise
{
    public string Question { get; set; } = "";
    public string Solution { get; set; } = "";
    public string? Hint { get; set; }
    public int PointsReward { get; set; } = 5;
}

public static class ExerciseRandomizer
{
    public static string SessionKey(int lessonId, string userId) => $"lex_{userId}_{lessonId}";
    public static string HistoryKey(int lessonId, string userId) => $"lex_hist_{userId}_{lessonId}";

    public static List<RuntimeExercise> CreateSet(int levelId, string? lessonTitle, int count = 10)
    {
        var list = new List<RuntimeExercise>();
        var used = new HashSet<string>();
        var title = (lessonTitle ?? "").ToLowerInvariant();

        int R(int min, int maxEx)
        {
            var b = new byte[4];
            RandomNumberGenerator.Fill(b);
            return min + (int)(BitConverter.ToUInt32(b) % (uint)Math.Max(1, maxEx - min));
        }

        void Add(string q, string sol, string? hint = null)
        {
            var k = q + "=>" + sol;
            if (!used.Add(k)) return;
            list.Add(new RuntimeExercise { Question = q, Solution = sol, Hint = hint, PointsReward = 5 });
        }

        int guard = 0;
        while (list.Count < count && guard++ < 500)
        {
            if (levelId <= 1)
            {
                var a = R(1, 25); var b = R(1, 20);
                switch (R(0, 6))
                {
                    case 0: Add($"Колко е {a} + {b}?", $"{a + b}"); break;
                    case 1: if (a >= b) Add($"Колко е {a} − {b}?", $"{a - b}"); break;
                    case 2: { var x = R(2, 12); var y = R(2, 12); Add($"Колко е {x} × {y}?", $"{x * y}"); break; }
                    case 3: { var y = R(2, 10); var x = y * R(2, 12); Add($"Колко е {x} ÷ {y}?", $"{x / y}"); break; }
                    case 4: Add($"Кое е по-голямо: {a} или {b}? (напиши числото)", a >= b ? $"{a}" : $"{b}"); break;
                    default: Add($"Колко е {a} + {b} + 1?", $"{a + b + 1}"); break;
                }
            }
            else if (levelId == 2)
            {
                var a = R(15, 120); var b = R(5, 50);
                switch (R(0, 5))
                {
                    case 0: Add($"Колко е {a} + {b}?", $"{a + b}"); break;
                    case 1: if (a > b) Add($"Колко е {a} − {b}?", $"{a - b}"); break;
                    case 2: { var p = R(5, 50); Add($"{p}% от 200 = ?", $"{2 * p}"); break; }
                    case 3: { var x = R(3, 15); var y = R(3, 15); Add($"Колко е {x} × {y}?", $"{x * y}"); break; }
                    default: { var n = R(5, 40); Add($"2 × {n} + 5 = ?", $"{2 * n + 5}"); break; }
                }
            }
            else if (levelId == 3)
            {
                switch (R(0, 5))
                {
                    case 0: { var x = R(2, 25); Add($"Реши: 2x = {2 * x}. x = ?", $"{x}"); break; }
                    case 1: { var a = R(3, 15); Add($"{a}² = ?", $"{a * a}"); break; }
                    case 2: { var a = R(2, 20); Add($"√{a * a} = ?", $"{a}"); break; }
                    case 3: { var m = R(2, 12); Add($"Наклон на y = {m}x − 1?", $"{m}"); break; }
                    default: { var x = R(1, 15); Add($"x + 7 = {x + 7}. x = ?", $"{x}"); break; }
                }
            }
            else
            {
                switch (R(0, 5))
                {
                    case 0: Add("Производна на x²? (напиши 2x)", "2x"); break;
                    case 1: { var n = R(3, 8); Add($"Производна на x^{n}? (напр. 3x^2)", $"{n}x^{n - 1}"); break; }
                    case 2: { var a = R(1, 9); var d = R(1, 9); Add($"det|{a} 0; 0 {d}| = ?", $"{a * d}"); break; }
                    case 3: { var x = R(2, 20); var y = R(2, 20); Add($"Средно на {x} и {y}?", $"{(x + y) / 2.0}"); break; }
                    default: Add("lim x→0 на x?", "0"); break;
                }
            }
        }

        while (list.Count < count)
        {
            var a = R(10, 80); var b = R(3, 30);
            Add($"Пресметни: {a} + {b}", $"{a + b}");
        }

        return list.Take(count).ToList();
    }

    public static string Serialize(List<RuntimeExercise> set) => JsonSerializer.Serialize(set);

    public static List<RuntimeExercise>? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<List<RuntimeExercise>>(json); }
        catch { return null; }
    }
}
