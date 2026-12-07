namespace MathematicsLessons.Models
{
    public class DiscordDayCell
    {
        public bool IsEmpty { get; set; }
        public DateTime Date { get; set; }
        public bool IsToday { get; set; }
        public bool IsHoliday { get; set; }
        public string? HolidayLabel { get; set; }
        public bool IsSessionDay { get; set; }
        public DateTime? SessionStart { get; set; }
        public DateTime? SessionEnd { get; set; }
        public bool IsLive { get; set; }
    }
}
