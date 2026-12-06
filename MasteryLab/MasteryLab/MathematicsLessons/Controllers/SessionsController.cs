using MathematicsLessons.Infrastructure.Data;
using MathematicsLessons.Infrastructure.Data.Entities;
using MathematicsLessons.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MathematicsLessons.Controllers;

/// Public Discord Q&A — Fridays & Saturdays 18:00, 2 hours, except holidays.
public class SessionsController : Controller
{
    public const int SessionHour = 18;
    public const int SessionDurationHours = 2;
    public const string DefaultInvite = "https://discord.gg/mathlessons";
    public const string DefaultVcChannel = "Voice · Public Classroom";
    public const string DefaultTextChannel = "#public-sessions";

    private readonly ApplicationDbContext _ctx;
    private readonly UserManager<User> _users;
    private readonly IConfiguration _config;

    public SessionsController(ApplicationDbContext ctx, UserManager<User> users, IConfiguration config)
    {
        _ctx = ctx;
        _users = users;
        _config = config;
    }

    private string InviteUrl =>
        _config["Discord:InviteUrl"] ?? DefaultInvite;

    private string VcChannel =>
        _config["Discord:VoiceChannel"] ?? DefaultVcChannel;

    private string TextChannel =>
        _config["Discord:TextChannel"] ?? DefaultTextChannel;

    /// Fixed Bulgarian public holidays (civil). Easter-related days omitted for simplicity.
    public static bool IsHoliday(DateTime date)
    {
        var d = date.Date;
        var fixedDays = new HashSet<(int M, int D)>
        {
            (1, 1),   // New Year
            (3, 3),   // Liberation Day
            (5, 1),   // Labour Day
            (5, 6),   // St George's Day
            (5, 24),  // Culture & Literacy Day
            (9, 6),   // Unification Day
            (9, 22),  // Independence Day
            (11, 1),  // National Awakeners (often observed)
            (12, 24), // Christmas Eve
            (12, 25), // Christmas
            (12, 26), // Second day of Christmas
        };
        if (fixedDays.Contains((d.Month, d.Day))) return true;
        // 3 March bridge sometimes — keep fixed set only
        return false;
    }

    public static string? HolidayName(DateTime date)
    {
        return (date.Month, date.Day) switch
        {
            (1, 1) => "Нова година",
            (3, 3) => "Ден на Освобождението",
            (5, 1) => "Ден на труда",
            (5, 6) => "Гергьовден",
            (5, 24) => "Ден на българската просвета и култура",
            (9, 6) => "Ден на Съединението",
            (9, 22) => "Ден на Независимостта",
            (11, 1) => "Ден на народните будители",
            (12, 24) => "Бъдни вечер",
            (12, 25) => "Рождество Христово",
            (12, 26) => "Втори ден на Коледа",
            _ => IsHoliday(date) ? "Празник" : null
        };
    }

    public static bool IsSessionWeekday(DateTime date) =>
        date.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;

    public static DateTime SessionStartOn(DateTime day) =>
        day.Date.AddHours(SessionHour);

    public static DateTime SessionEndOn(DateTime day) =>
        SessionStartOn(day).AddHours(SessionDurationHours);

    /// Next Fri/Sat session start that is not a holiday (from "from" forward).
    public static DateTime GetNextSessionStart(DateTime from)
    {
        var d = from.Date;
        for (var i = 0; i < 60; i++)
        {
            var day = d.AddDays(i);
            if (!IsSessionWeekday(day) || IsHoliday(day)) continue;
            var start = SessionStartOn(day);
            var end = SessionEndOn(day);
            // If we're still inside today's session window, that is "next"/current
            if (from < end && (i > 0 || from < end))
            {
                if (from < start || (from >= start && from < end))
                    return start;
            }
        }
        // fallback
        return SessionStartOn(from.Date.AddDays(7));
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? year, int? month)
    {
        // Only subscribers (and staff) — free users redirected
        if (!(User.IsInRole("Teacher") || User.IsInRole("Admin")))
        {
            var gateUser = await _users.GetUserAsync(User);
            if (gateUser == null || gateUser.SubId == null)
            {
                TempData["Error"] = "Публичните сесии са достъпни само с абонамент (Месечен / Годишен).";
                return RedirectToAction("Plans", "Subscription");
            }
        }

        var now = DateTime.Now;
        var y = year ?? now.Year;
        var m = month ?? now.Month;
        if (m < 1 || m > 12) m = now.Month;

        var first = new DateTime(y, m, 1);
        var daysInMonth = DateTime.DaysInMonth(y, m);
        var startPad = ((int)first.DayOfWeek + 6) % 7; // Monday=0

        var cells = new List<DiscordDayCell>();
        for (var i = 0; i < startPad; i++)
            cells.Add(new DiscordDayCell { IsEmpty = true });

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(y, m, day);
            var holiday = IsHoliday(date);
            var sessionDay = IsSessionWeekday(date) && !holiday;
            cells.Add(new DiscordDayCell
            {
                Date = date,
                IsToday = date.Date == now.Date,
                IsHoliday = holiday,
                HolidayLabel = HolidayName(date),
                IsSessionDay = sessionDay,
                SessionStart = sessionDay ? SessionStartOn(date) : null,
                SessionEnd = sessionDay ? SessionEndOn(date) : null,
                IsLive = sessionDay && now >= SessionStartOn(date) && now < SessionEndOn(date)
            });
        }

        var nextStart = GetNextSessionStart(now);
        var nextEnd = nextStart.AddHours(SessionDurationHours);
        var isLive = now >= nextStart && now < nextEnd;
        var secondsToNext = isLive ? 0 : Math.Max(0, (int)(nextStart - now).TotalSeconds);
        var secondsLeftLive = isLive ? Math.Max(0, (int)(nextEnd - now).TotalSeconds) : 0;

        // Optional DB schedules overlapping this month
        var monthEnd = first.AddMonths(1);
        var dbSessions = await _ctx.Schedules.AsNoTracking()
            .Where(s => s.IsPublic && s.SelectedDateTime >= first && s.SelectedDateTime < monthEnd)
            .OrderBy(s => s.SelectedDateTime)
            .ToListAsync();

        var me = await _users.GetUserAsync(User);
        var myIds = me == null
            ? new HashSet<int>()
            : (await _ctx.SessionAttendances.Where(a => a.UserId == me.Id).Select(a => a.ScheduleId).ToListAsync()).ToHashSet();

        var vm = new DiscordCalendarVm
        {
            Year = y,
            Month = m,
            MonthTitle = first.ToString("MMMM yyyy"),
            Cells = cells,
            NextSessionStart = nextStart,
            NextSessionEnd = nextEnd,
            IsLive = isLive,
            SecondsToNext = secondsToNext,
            SecondsLeftInSession = secondsLeftLive,
            DiscordInviteUrl = InviteUrl,
            VoiceChannel = VcChannel,
            TextChannel = TextChannel,
            DbSessions = dbSessions,
            JoinedIds = myIds,
            PrevYear = m == 1 ? y - 1 : y,
            PrevMonth = m == 1 ? 12 : m - 1,
            NextYear = m == 12 ? y + 1 : y,
            NextMonth = m == 12 ? 1 : m + 1
        };
        return View(vm);
    }


    // ----- Admin / Teacher: mark extra public sessions -----
    [Authorize(Roles = "Teacher,Admin")]
    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        var list = await _ctx.Schedules.AsNoTracking()
            .OrderByDescending(s => s.SelectedDateTime)
            .Take(80)
            .ToListAsync();
        return View(list);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Schedule
        {
            Title = "Публична Discord сесия",
            SelectedDateTime = DateTime.Now.AddDays(1).Date.AddHours(18),
            DurationMinutes = 120,
            IsPublic = true,
            DiscordInviteUrl = InviteUrl,
            DiscordChannel = TextChannel,
            TopicFocus = ""
        });
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Schedule model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
            ModelState.AddModelError("Title", "Заглавието е задължително.");
        if (!ModelState.IsValid)
            return View(model);

        model.IsPublic = true;
        if (string.IsNullOrWhiteSpace(model.DiscordInviteUrl))
            model.DiscordInviteUrl = InviteUrl;
        if (string.IsNullOrWhiteSpace(model.DiscordChannel))
            model.DiscordChannel = TextChannel;
        model.DurationMinutes = model.DurationMinutes >= 90 ? 120 : 60;

        _ctx.Schedules.Add(model);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Публичната сесия е добавена в календара.";
        return RedirectToAction(nameof(Index));
    }


    [Authorize(Roles = "Teacher,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var s = await _ctx.Schedules.FindAsync(id);
        if (s == null) return NotFound();
        return View(s);
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Schedule model)
    {
        var s = await _ctx.Schedules.FindAsync(id);
        if (s == null) return NotFound();
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError("Title", "Заглавието е задължително.");
            return View(model);
        }
        s.Title = model.Title.Trim();
        s.Description = model.Description;
        s.TopicFocus = model.TopicFocus;
        s.SelectedDateTime = model.SelectedDateTime;
        // Only 60 or 120 minutes for public sessions
        s.DurationMinutes = model.DurationMinutes >= 90 ? 120 : 60;
        s.DiscordInviteUrl = string.IsNullOrWhiteSpace(model.DiscordInviteUrl) ? InviteUrl : model.DiscordInviteUrl;
        s.DiscordChannel = string.IsNullOrWhiteSpace(model.DiscordChannel) ? TextChannel : model.DiscordChannel;
        s.IsPublic = true;
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Сесията е обновена.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Teacher,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _ctx.Schedules.FindAsync(id);
        if (s != null)
        {
            _ctx.Schedules.Remove(s);
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "Сесията е изтрита.";
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int id)
    {
        var me = await _users.GetUserAsync(User);
        if (me == null) return Challenge();
        var session = await _ctx.Schedules.FindAsync(id);
        if (session == null) return NotFound();

        if (!await _ctx.SessionAttendances.AnyAsync(a => a.UserId == me.Id && a.ScheduleId == id))
        {
            _ctx.SessionAttendances.Add(new SessionAttendance { UserId = me.Id, ScheduleId = id });
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "RSVP е запазено. Присъединете се към гласовия канал, когато сесията започне.";
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(int id)
    {
        var me = await _users.GetUserAsync(User);
        if (me == null) return Challenge();
        var row = await _ctx.SessionAttendances.FirstOrDefaultAsync(a => a.UserId == me.Id && a.ScheduleId == id);
        if (row != null)
        {
            _ctx.SessionAttendances.Remove(row);
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "Напусна сесията.";
        }
        return RedirectToAction(nameof(Index));
    }
}