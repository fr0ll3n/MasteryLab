using MathematicsLessons.Infrastructure.Data;
using MathematicsLessons.Infrastructure.Data.Entities;
using MathematicsLessons.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MathematicsLessons.Controllers;

/// 150 questions: 10 per grade band (1–12 + college 13–15). New set each visit.
[Authorize]
public class PlacementController : Controller
{
    private const string SessionKey = "placement_set_v3";
    private readonly ApplicationDbContext _ctx;
    private readonly UserManager<User> _users;

    public PlacementController(ApplicationDbContext ctx, UserManager<User> users)
    {
        _ctx = ctx;
        _users = users;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Тест за ниво";
        var set = PlacementQuestionBank.BuildAttempt(perBand: 10)
            .OrderBy(q => q.GradeBand)
            .ThenBy(q => q.Index)
            .ToList();
        HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(set.Select(q => q.Index).ToList()));
        return View(set);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(int[] answers)
    {
        answers ??= Array.Empty<int>();

        var json = HttpContext.Session.GetString(SessionKey);
        List<PlacementQuestionBank.Item> set;
        if (!string.IsNullOrEmpty(json))
        {
            var indices = JsonSerializer.Deserialize<List<int>>(json) ?? new();
            var byIndex = PlacementQuestionBank.All.ToDictionary(q => q.Index);
            set = indices.Where(i => byIndex.ContainsKey(i)).Select(i => byIndex[i]).ToList();
        }
        else
        {
            set = PlacementQuestionBank.BuildAttempt(10);
        }

        HttpContext.Session.Remove(SessionKey);

        var a = new int[set.Count];
        for (var i = 0; i < set.Count; i++)
            a[i] = i < answers.Length ? answers[i] : -1;

        var totalCorrect = 0;
        var highest = 1;
        var bandStats = new List<(int Band, string Label, int Correct, int Total, double Pct)>();

        for (var band = 1; band <= 15; band++)
        {
            var idxs = Enumerable.Range(0, set.Count).Where(i => set[i].GradeBand == band).ToList();
            if (idxs.Count == 0) continue;
            var c = idxs.Count(i => a[i] == set[i].CorrectIndex);
            totalCorrect += c;
            var pct = idxs.Count == 0 ? 0 : 100.0 * c / idxs.Count;
            bandStats.Add((band, PlacementQuestionBank.BandLabel(band), c, idxs.Count, pct));
            // pass band if ≥60%
            if (c * 10 >= 6 * idxs.Count) highest = band;
            else if (band > 1) break;
        }

        // Bulgarian school grade 2–6 from overall percent
        var overallPct = set.Count == 0 ? 0 : 100.0 * totalCorrect / set.Count;
        int grade = overallPct switch
        {
            >= 90 => 6,
            >= 75 => 5,
            >= 60 => 4,
            >= 45 => 3,
            _ => 2
        };
        string gradeWord = grade switch
        {
            6 => "Отличен",
            5 => "Много добър",
            4 => "Добър",
            3 => "Среден",
            _ => "Слаб"
        };

        // Weak bands: below 60% (and at least one wrong)
        var weak = bandStats
            .Where(b => b.Pct < 60)
            .OrderBy(b => b.Pct)
            .ThenBy(b => b.Band)
            .Take(5)
            .ToList();

        // Strongest solid band (highest with ≥60%)
        var solid = bandStats.Where(b => b.Pct >= 60).OrderByDescending(b => b.Band).FirstOrDefault();

        // Map highest band → course level sort (1 Beginner, 2 Intermediate, 3 Advanced, 4 College)
        var levelSort = highest switch
        {
            <= 4 => 1,
            <= 7 => 2,
            <= 12 => 3,
            _ => 4
        };

        var level = await _ctx.Levels.AsNoTracking()
            .OrderBy(l => l.SortOrder)
            .Skip(levelSort - 1)
            .FirstOrDefaultAsync()
            ?? await _ctx.Levels.OrderBy(l => l.SortOrder).FirstAsync();

        ViewBag.Score = totalCorrect;
        ViewBag.MaxScore = set.Count;
        ViewBag.OverallPercent = Math.Round(overallPct, 1);
        ViewBag.Grade = grade;
        ViewBag.GradeWord = gradeWord;
        ViewBag.HighestBand = highest;
        ViewBag.BandLabel = PlacementQuestionBank.BandLabel(highest);
        ViewBag.LevelName = level.Name;
        ViewBag.LevelId = level.Id;
        ViewBag.GradeRange = level.GradeRange;
        ViewBag.WeakBands = weak.Select(w => $"{w.Label}: {w.Correct}/{w.Total} ({w.Pct:0}%)").ToList();
        ViewBag.SolidBand = solid.Band > 0
            ? $"{solid.Label} ({solid.Correct}/{solid.Total}, {solid.Pct:0}%)"
            : "Няма стабилно премината лента";
        ViewBag.BandDetails = bandStats
            .Select(b => $"{b.Label}: {b.Correct}/{b.Total} ({b.Pct:0}%)")
            .ToList();

        var me = await _users.GetUserAsync(User);
        if (me != null)
        {
            await _ctx.Notifications.AddAsync(new Notification
            {
                UserId = me.Id,
                Title = "Резултат от тест за ниво",
                Body = $"Оценка {grade} ({gradeWord}). Препоръчан път: {level.Name} ({level.GradeRange}). Точки: {totalCorrect}/{set.Count}.",
                Link = $"/Classroom/Level/{level.Id}"
            });
            await _ctx.SaveChangesAsync();
        }

        return View("Result");
    }
}
