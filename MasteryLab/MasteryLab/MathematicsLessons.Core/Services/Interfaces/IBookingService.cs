using MathematicsLessons.Infrastructure.Data.Entities;

namespace MathematicsLessons.Core.Services.Interfaces;

public interface IBookingService
{
    /// Morning window [8:00, 13:00), afternoon [15:00, 22:00). Break 13:00–15:00.
    const int MorningStart = 8;
    const int MorningEnd = 13;
    const int AfternoonStart = 15;
    const int AfternoonEnd = 22;

    Task<List<AppointmentPlan>> GetDurationPlansAsync();
    Task<int> SessionsUsedThisMonthAsync(string userId);
    Task<List<(string Id, string Name)>> GetTeachersAsync();

    /// Hours (0–23) when this teacher can start a session of the given length on that calendar day.
    Task<List<int>> GetAvailableHoursAsync(string teacherId, DateTime day, int durationMinutes);

    /// Upcoming days (inclusive range) that still have at least one free start hour for this teacher.
    Task<List<DateTime>> GetAvailableDaysAsync(string teacherId, int durationMinutes, int daysAhead = 45);

    Task<(bool Ok, string Message, Appointment? Appointment)> CompletePaidBookingAsync(
        User user, DateTime start, int planId, string teacherId, string? notes);
}
