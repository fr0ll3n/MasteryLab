namespace MathematicsLessons.Models
{
    public class TopicBlock
    {
        public MathematicsLessons.Infrastructure.Data.Entities.Topic Topic { get; set; } = null!;
        public List<LessonRow> Lessons { get; set; } = new();
    }
}
