namespace MathematicsLessons.Models
{
    public class LevelProgressRow
    {
        public string LevelName { get; set; } = "";
        public int LevelId { get; set; }
        public int Completed { get; set; }
        public int Total { get; set; }
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Completed / Total);
        public bool HasCertificate { get; set; }
        public List<LessonProgressRow> Lessons { get; set; } = new();
    }
}
