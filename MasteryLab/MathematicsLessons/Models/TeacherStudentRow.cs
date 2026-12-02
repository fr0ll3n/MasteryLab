namespace MathematicsLessons.Models
{
    public class TeacherStudentRow
    {
        public string UserId { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Plan { get; set; } = "Безплатен";
        public int Points { get; set; }
        public int StreakDays { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalLessons { get; set; }
        public DateTime? LastActivity { get; set; }
    }
}
