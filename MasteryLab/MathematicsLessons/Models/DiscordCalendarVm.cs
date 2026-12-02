using MathematicsLessons.Infrastructure.Data.Entities;

namespace MathematicsLessons.Models
{
    public class DiscordCalendarVm
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthTitle { get; set; } = "";
        public List<DiscordDayCell> Cells { get; set; } = new();
        public DateTime NextSessionStart { get; set; }
        public DateTime NextSessionEnd { get; set; }
        public bool IsLive { get; set; }
        public int SecondsToNext { get; set; }
        public int SecondsLeftInSession { get; set; }
        public string DiscordInviteUrl { get; set; } = "";
        public string VoiceChannel { get; set; } = "";
        public string TextChannel { get; set; } = "";
        public List<Schedule> DbSessions { get; set; } = new();
        public HashSet<int> JoinedIds { get; set; } = new();
        public int PrevYear { get; set; }
        public int PrevMonth { get; set; }
        public int NextYear { get; set; }
        public int NextMonth { get; set; }
    }
}
