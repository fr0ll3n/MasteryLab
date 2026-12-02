namespace MathematicsLessons.Models
{
    public class TeacherStudentProgressPage
    {
        public TeacherStudentRow Student { get; set; } = new();
        public List<LevelProgressRow> Levels { get; set; } = new();
    }
}
