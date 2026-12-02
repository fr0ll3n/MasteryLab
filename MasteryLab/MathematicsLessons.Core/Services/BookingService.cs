using MathematicsLessons.Infrastructure.Data;
using MathematicsLessons.Infrastructure.Data.Entities;
using MathematicsLessons.Core.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MathematicsLessons.Core.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _ctx;
    private readonly INotificationService _notify;
    private readonly UserManager<User> _users;

    public BookingService(ApplicationDbContext ctx, INotificationService notify, UserManager<User> users)
    {
        _ctx = ctx;
        _notify = notify;
        _users = users;
    }

    public Task<List<AppointmentPlan>> GetDurationPlansAsync() =>
        _ctx.AppointmentPlans.OrderBy(p => p.DurationMinutes).ToListAsync();

    public async Task<int> SessionsUsedThisMonthAsync(string userId)
    {
        var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        return await _ctx.Appointments.CountAsync(a =>
            a.UserId == userId && a.Date >= monthStart && a.Status != "Cancelled");
    }

    public async Task<List<(string Id, string Name)>> GetTeachersAsync()
    {
        var teachers = await _users.GetUsersInRoleAsync("Teacher");
        var admins = await _users.GetUsersInRoleAsync("Admin");
        var map = new Dictionary<string, string>();
        foreach (var u in teachers.Concat(admins))
        {
            var name = $"{u.FirstName} {u.LastName}".Trim();
            if (string.IsNullOrWhiteSpace(name)) name = u.Email ?? u.UserName ?? u.Id;
            map[u.Id] = name;
        }
        return map.OrderBy(kv => kv.Value).Select(kv => (kv.Key, kv.Value)).ToList();
    }

    /// Legal start hours: 8–12 (morning, session must end by 13) and 15–21 (end by 22).
    private static IEnumerable<int> CandidateStartHours(int durationMinutes)
    {
        var hours = new List<int>();
        // Morning [8, 13)
        for (var h = IBookingService.MorningStart; h < IBookingService.MorningEnd; h++)
        {
            var end = TimeSpan.FromHours(h).Add(TimeSpan.FromMinutes(durationMinutes));
            if (end <= TimeSpan.FromHours(IBookingService.MorningEnd))
                hours.Add(h);
        }
        // Afternoon [15, 22)
        for (var h = IBookingService.AfternoonStart; h < IBookingService.AfternoonEnd; h++)
        {
            var end = TimeSpan.FromHours(h).Add(TimeSpan.FromMinutes(durationMinutes));
            if (end <= TimeSpan.FromHours(IBookingService.AfternoonEnd))
                hours.Add(h);
        }
        return hours;
    }

    private static bool Overlaps(DateTime aStart, int aMinutes, DateTime bStart, int bMinutes)
    {
        var aEnd = aStart.AddMinutes(aMinutes);
        var bEnd = bStart.AddMinutes(bMinutes);
        return aStart < bEnd && bStart < aEnd;
    }

    private async Task<List<Appointment>> LoadTeacherDayAsync(string teacherId, DateTime day)
    {
        var from = day.Date;
        var to = day.Date.AddDays(1);
        return await _ctx.Appointments.AsNoTracking()
            .Where(a => a.TeacherId == teacherId
                        && a.Status != "Cancelled"
                        && a.Date >= from && a.Date < to)
            .ToListAsync();
    }

    public async Task<List<int>> GetAvailableHoursAsync(string teacherId, DateTime day, int durationMinutes)
    {
        var result = new List<int>();
        if (string.IsNullOrEmpty(teacherId) || day.Date < DateTime.Today)
            return result;

        var existing = await LoadTeacherDayAsync(teacherId, day.Date);
        var minStart = DateTime.Now.AddHours(2); // lead time

        foreach (var h in CandidateStartHours(durationMinutes))
        {
            var start = day.Date.AddHours(h);
            if (start < minStart) continue;

            var clash = existing.Any(a => Overlaps(start, durationMinutes, a.Date, a.DurationMinutes));
            if (!clash) result.Add(h);
        }
        return result;
    }

    public async Task<List<DateTime>> GetAvailableDaysAsync(string teacherId, int durationMinutes, int daysAhead = 45)
    {
        var days = new List<DateTime>();
        if (string.IsNullOrEmpty(teacherId)) return days;

        var startDay = DateTime.Today;
        for (var i = 0; i <= daysAhead; i++)
        {
            var d = startDay.AddDays(i);
            var hours = await GetAvailableHoursAsync(teacherId, d, durationMinutes);
            if (hours.Count > 0) days.Add(d.Date);
        }
        return days;
    }

    public async Task<(bool Ok, string Message, Appointment? Appointment)> CompletePaidBookingAsync(
        User user, DateTime start, int planId, string teacherId, string? notes)
    {
        if (user.SubId == null || user.Sub == null || !user.Sub.IncludesPrivateSessions)
            return (false, "Private sessions are only for Monthly / Annual subscribers.", null);

        var plan = await _ctx.AppointmentPlans.FindAsync(planId);
        if (plan == null) return (false, "Invalid duration plan.", null);
        if (string.IsNullOrWhiteSpace(teacherId))
            return (false, "Please select a teacher.", null);

        var teacher = await _users.FindByIdAsync(teacherId);
        if (teacher == null) return (false, "Teacher not found.", null);

        if (start < DateTime.Now.AddHours(2))
            return (false, "Pick a time at least 2 hours from now.", null);

        var end = start.AddMinutes(plan.DurationMinutes);
        var allowed = CandidateStartHours(plan.DurationMinutes).Contains(start.Hour)
                      && start.Minute == 0
                      && end.Date == start.Date;
        // also ensure end fits window
        var endTs = end.TimeOfDay;
        var inMorning = start.Hour >= IBookingService.MorningStart && endTs <= TimeSpan.FromHours(IBookingService.MorningEnd);
        var inAfternoon = start.Hour >= IBookingService.AfternoonStart && endTs <= TimeSpan.FromHours(IBookingService.AfternoonEnd);
        if (!inMorning && !inAfternoon)
            return (false, "Teachers work 08:00–13:00 and 15:00–22:00 (break 13:00–15:00).", null);

        var used = await SessionsUsedThisMonthAsync(user.Id);
        if (used >= user.Sub.MaxSessionsPerMonth)
            return (false, $"Monthly private-session limit reached ({user.Sub.MaxSessionsPerMonth}).", null);

        var freeHours = await GetAvailableHoursAsync(teacherId, start.Date, plan.DurationMinutes);
        if (!freeHours.Contains(start.Hour))
            return (false, "That slot is taken or outside working hours. Choose another time.", null);

        await using var tx = await _ctx.Database.BeginTransactionAsync();

        var receipt = new Receipt
        {
            SubTotal = plan.Price,
            Kind = "Session",
            CreatedAt = DateTime.UtcNow
        };
        _ctx.Receipts.Add(receipt);
        await _ctx.SaveChangesAsync();

        var meetCode = Guid.NewGuid().ToString("N")[..10];
        var appt = new Appointment
        {
            UserId = user.Id,
            TeacherId = teacherId,
            Date = start,
            DurationMinutes = plan.DurationMinutes,
            AppointmentPlanId = plan.Id,
            ReceiptId = receipt.Id,
            Status = "Booked",
            Notes = notes,
            MeetingLink = $"https://meet.google.com/{meetCode}"
        };
        _ctx.Appointments.Add(appt);
        await _ctx.SaveChangesAsync();
        await tx.CommitAsync();

        await _notify.NotifyAsync(user.Id, "Private session booked",
            $"{start:dd MMM HH:mm} · {plan.Name}. Open the session page for the meet link.",
            $"/Booking/Session/{appt.Id}");

        return (true, "Booked successfully.", appt);
    }
}
