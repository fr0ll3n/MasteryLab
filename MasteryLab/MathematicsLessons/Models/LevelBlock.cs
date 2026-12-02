namespace MathematicsLessons.Models
{
    public class LevelBlock
    {
        public MathematicsLessons.Infrastructure.Data.Entities.Level Level { get; set; } = null!;
        public bool IsUnlocked { get; set; }
        public int Completed { get; set; }
        public int Total { get; set; }
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Completed / Total);
        public bool HasCertificate { get; set; }
        public List<TopicBlock> Topics { get; set; } = new();
    }
}