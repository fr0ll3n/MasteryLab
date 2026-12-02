namespace MathematicsLessons.Models
{
    public class CourseStatVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? GradeRange { get; set; }
        public string? Description { get; set; }
        public int LessonCount { get; set; }
        public int TopicCount { get; set; }
        public int SortOrder { get; set; }
    }
}
