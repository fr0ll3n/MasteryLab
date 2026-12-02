namespace MathematicsLessons.Models
{
    public class AdminStatsVm
    {
        public int TotalUsers { get; set; }
        public int FreeUsers { get; set; }
        public int TotalSubscribers { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalLessons { get; set; }
        public int LessonsWithVideo { get; set; }
        public int LessonsWithoutVideo { get; set; }
        public int TotalCourses { get; set; }
        public int TotalTopics { get; set; }
        public int TotalExercises { get; set; }
        public int CompletionsThisMonth { get; set; }
        public int ActiveLearners7d { get; set; }
        public int CertificatesIssued { get; set; }
        public int BookingsThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public int VideoCoveragePercent { get; set; }
        public int SubscriberPercent { get; set; }
    }
}
