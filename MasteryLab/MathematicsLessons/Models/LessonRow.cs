namespace MathematicsLessons.Models
{
    public class LessonRow
    {
        public MathematicsLessons.Infrastructure.Data.Entities.Lesson Lesson { get; set; } = null!;
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
    }
}
