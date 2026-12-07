namespace MathematicsLessons.Models
{
    public class SearchHit
    {
        public int LessonId { get; set; }
        public string LessonTitle { get; set; } = "";
        public string LevelName { get; set; } = "";
        public string TopicName { get; set; } = "";
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
    }
}
