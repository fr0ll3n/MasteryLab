using MathematicsLessons.Infrastructure.Data;
using MathematicsLessons.Infrastructure.Data.Entities;
using MathematicsLessons.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MathematicsLessons.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _ctx;
    private readonly UserManager<User> _users;
    private readonly RoleManager<IdentityRole> _roles;

    public AdminController(ApplicationDbContext ctx, UserManager<User> users, RoleManager<IdentityRole> roles)
    {
        _ctx = ctx;
        _users = users;
        _roles = roles;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var weekAgo = now.AddDays(-7);

        var totalUsers = await _ctx.Users.CountAsync();
        var totalSubs = await _ctx.Users.CountAsync(u => u.SubId != null);
        var freeUsers = Math.Max(0, totalUsers - totalSubs);

        var completedMonth = await _ctx.LessonProgress.CountAsync(p =>
            p.IsCompleted && p.CompletedAt != null && p.CompletedAt >= monthStart);
        var activeWeek = await _ctx.LessonProgress
            .Where(p => p.UpdatedAt >= weekAgo)
            .Select(p => p.UserId)
            .Distinct()
            .CountAsync();

        var totalLessons = await _ctx.Lessons.CountAsync();
        var withVideo = await _ctx.Lessons.CountAsync(l => l.Video != null && l.Video != "");
        var exercises = await _ctx.Exercises.CountAsync();
        var certificates = await _ctx.Certificates.CountAsync();
        var bookingsMonth = await _ctx.Appointments.CountAsync(a =>
            a.Date >= monthStart && a.Status != "Cancelled");
        var revenueMonth = await _ctx.Receipts
            .Where(r => r.CreatedAt >= monthStart)
            .SumAsync(r => (decimal?)r.SubTotal) ?? 0m;

        var vm = new AdminStatsVm
        {
            TotalUsers = totalUsers,
            FreeUsers = freeUsers,
            TotalSubscribers = totalSubs,
            TotalTeachers = (await _users.GetUsersInRoleAsync("Teacher")).Count,
            TotalLessons = totalLessons,
            LessonsWithVideo = withVideo,
            LessonsWithoutVideo = totalLessons - withVideo,
            TotalCourses = await _ctx.Levels.CountAsync(),
            TotalTopics = await _ctx.Topics.CountAsync(),
            TotalExercises = exercises,
            CompletionsThisMonth = completedMonth,
            ActiveLearners7d = activeWeek,
            CertificatesIssued = certificates,
            BookingsThisMonth = bookingsMonth,
            RevenueThisMonth = revenueMonth,
            VideoCoveragePercent = totalLessons == 0 ? 0 : (int)Math.Round(100.0 * withVideo / totalLessons),
            SubscriberPercent = totalUsers == 0 ? 0 : (int)Math.Round(100.0 * totalSubs / totalUsers)
        };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? q)
    {
        var query = _ctx.Users.Include(u => u.Sub).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(u =>
                (u.Email != null && u.Email.Contains(q)) ||
                u.FirstName.Contains(q) ||
                u.LastName.Contains(q));
        }
        var list = await query.OrderBy(u => u.Email).Take(300).ToListAsync();

        // Batch role lookup (one query) instead of GetRolesAsync per user (N+1).
        var ids = list.Select(u => u.Id).ToList();
        var rolePairs = await (from ur in _ctx.UserRoles
                               join r in _ctx.Roles on ur.RoleId equals r.Id
                               where ids.Contains(ur.UserId)
                               select new { ur.UserId, r.Name })
                              .ToListAsync();
        var rolesByUser = rolePairs
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Name!).ToList());

        var rows = list.Select(u =>
        {
            var roles = rolesByUser.TryGetValue(u.Id, out var r) ? r : new List<string>();
            return new AdminUserRow
            {
                User = u,
                IsTeacher = roles.Contains("Teacher"),
                IsAdmin = roles.Contains("Admin"),
                Roles = string.Join(", ", roles)
            };
        }).ToList();
        ViewBag.Search = q;
        return View(rows);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MakeTeacherByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Въведи email.";
            return RedirectToAction(nameof(Users));
        }
        if (!await _roles.RoleExistsAsync("Teacher"))
            await _roles.CreateAsync(new IdentityRole("Teacher"));
        var u = await _users.FindByEmailAsync(email.Trim());
        if (u == null)
        {
            TempData["Error"] = "Няма потребител с този email.";
            return RedirectToAction(nameof(Users));
        }
        if (!await _users.IsInRoleAsync(u, "Teacher"))
            await _users.AddToRoleAsync(u, "Teacher");
        TempData["Success"] = $"{u.Email} вече е Учител.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MakeTeacher(string id)
    {
        if (!await _roles.RoleExistsAsync("Учител"))
            await _roles.CreateAsync(new IdentityRole("Teacher"));
        var u = await _users.FindByIdAsync(id);
        if (u != null && !await _users.IsInRoleAsync(u, "Teacher"))
            await _users.AddToRoleAsync(u, "Teacher");
        TempData["Success"] = "Добавена роля на Учител.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveTeacher(string id)
    {
        var u = await _users.FindByIdAsync(id);
        if (u != null && await _users.IsInRoleAsync(u, "Teacher"))
            await _users.RemoveFromRoleAsync(u, "Teacher");
        TempData["Success"] = "Премахната роля на Учител.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MakeAdmin(string id)
    {
        if (!await _roles.RoleExistsAsync("Admin"))
            await _roles.CreateAsync(new IdentityRole("Admin"));
        var u = await _users.FindByIdAsync(id);
        if (u != null && !await _users.IsInRoleAsync(u, "Admin"))
            await _users.AddToRoleAsync(u, "Admin");
        TempData["Success"] = "Добавена роля на Администратор.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Plans() =>
        View(await _ctx.Subs.OrderBy(s => s.PricePerMonth).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> EditPlan(int id)
    {
        var p = await _ctx.Subs.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlan(int id, Sub model)
    {
        if (id != model.Id) return BadRequest();
        _ctx.Update(model);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Планът е запазен.";
        return RedirectToAction(nameof(Plans));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlan(int id)
    {
        var plan = await _ctx.Subs.FindAsync(id);
        if (plan != null)
        {
            _ctx.Subs.Remove(plan);
            await _ctx.SaveChangesAsync();
            TempData["Success"] = "Засечен план.";
        }
        return RedirectToAction(nameof(Plans));
    }

    [HttpGet]
    public async Task<IActionResult> SessionPlans() =>
        View(await _ctx.AppointmentPlans.OrderBy(p => p.DurationMinutes).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSessionPlan(AppointmentPlan model)
    {
        if (model.Id == 0) _ctx.AppointmentPlans.Add(model);
        else _ctx.Update(model);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Запазен план за сесия.";
        return RedirectToAction(nameof(SessionPlans));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSessionPlan(int id)
    {
        var p = await _ctx.AppointmentPlans.FindAsync(id);
        if (p != null) { _ctx.Remove(p); await _ctx.SaveChangesAsync(); }
        return RedirectToAction(nameof(SessionPlans));
    }

    [HttpGet]
    public async Task<IActionResult> PublicSessions() =>
        View(await _ctx.Schedules.OrderByDescending(s => s.SelectedDateTime).Take(50).ToListAsync());

    [HttpGet]
    public IActionResult CreatePublicSession() => View(new Schedule
    {
        SelectedDateTime = DateTime.Now.AddDays(1).Date.AddHours(18),
        DurationMinutes = 60,
        IsPublic = true,
        DiscordChannel = "#public-sessions",
        Title = "Сесии за въпроси и отговори"
    });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePublicSession(Schedule model)
    {
        model.IsPublic = true;
        _ctx.Schedules.Add(model);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Създадена публична сесия.";
        return RedirectToAction(nameof(PublicSessions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePublicSession(int id)
    {
        var s = await _ctx.Schedules.FindAsync(id);
        if (s != null) { _ctx.Remove(s); await _ctx.SaveChangesAsync(); }
        return RedirectToAction(nameof(PublicSessions));
    }

    [HttpGet]
    public async Task<IActionResult> Bookings() =>
        View(await _ctx.Appointments.Include(a => a.User).Include(a => a.AppointmentPlan)
            .OrderByDescending(a => a.Date).Take(100).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> StudentLessons(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user == null) return NotFound();
        var list = await _ctx.Appointments.AsNoTracking()
            .Include(a => a.AppointmentPlan)
            .Where(a => a.UserId == id)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
        ViewBag.Student = user;
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> EditBooking(int id)
    {
        var a = await _ctx.Appointments.Include(x => x.User).Include(x => x.AppointmentPlan)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) return NotFound();
        ViewBag.Plans = await _ctx.AppointmentPlans.OrderBy(p => p.DurationMinutes).ToListAsync();
        ViewBag.Teachers = await _users.GetUsersInRoleAsync("Teacher");
        return View(a);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBooking(int id, DateTime date, string teacherId, int appointmentPlanId, string status, string? notes, string? meetingLink)
    {
        var a = await _ctx.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        var plan = await _ctx.AppointmentPlans.FindAsync(appointmentPlanId);
        a.Date = date;
        a.TeacherId = string.IsNullOrWhiteSpace(teacherId) ? a.TeacherId : teacherId;
        a.AppointmentPlanId = appointmentPlanId;
        if (plan != null) a.DurationMinutes = plan.DurationMinutes;
        a.Status = string.IsNullOrWhiteSpace(status) ? a.Status : status.Trim();
        a.Notes = notes;
        a.MeetingLink = meetingLink;
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Private lesson updated.";
        return RedirectToAction(nameof(StudentLessons), new { id = a.UserId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var a = await _ctx.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        var uid = a.UserId;
        _ctx.Appointments.Remove(a);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Private lesson removed.";
        return RedirectToAction(nameof(StudentLessons), new { id = uid });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var a = await _ctx.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        a.Status = "Cancelled";
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Private lesson cancelled.";
        return RedirectToAction(nameof(StudentLessons), new { id = a.UserId });
    }

}
