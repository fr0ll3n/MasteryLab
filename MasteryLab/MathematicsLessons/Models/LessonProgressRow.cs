namespace MathematicsLessons.Models
{
    public class LessonProgressRow
    {
        public string Title { get; set; } = "";
        public string TopicName { get; set; } = "";
        public bool VideoWatched { get; set; }
        public bool ExercisesPassed { get; set; }
        public bool IsCompleted { get; set; }
        public int WatchedPercent { get; set; }
    }
}
