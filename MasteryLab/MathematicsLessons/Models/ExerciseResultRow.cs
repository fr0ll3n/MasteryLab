namespace MathematicsLessons.Models
{
    public class ExerciseResultRow
    {
        public int Number { get; set; }
        public string Question { get; set; } = "";
        public string Given { get; set; } = "";
        public string CorrectSolution { get; set; } = "";
        public string? Hint { get; set; }
        public bool IsCorrect { get; set; }
    }
}
