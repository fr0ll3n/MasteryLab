using MathematicsLessons.Infrastructure.Data.Entities;
using MathematicsLessons.Core.Services;

namespace MathematicsLessons.Models;

public class LessonPage
{
    public Lesson Lesson { get; set; } = null!;
    public bool IsUnlocked { get; set; }
    public bool IsCompleted { get; set; }
    public int WatchedPercent { get; set; }
    public double ResumeSeconds { get; set; }
    public Lesson? NextLesson { get; set; }
    public bool CanUpload { get; set; }
    public bool VideoWatched { get; set; }
    public bool ExercisesPassed { get; set; }
    public bool CanPractice { get; set; }
    public bool? PracticeCorrect { get; set; }
    public string? PracticeMessage { get; set; }
    /// Randomized set for this attempt (session-backed).
    public List<RuntimeExercise> Exercises { get; set; } = new();
}
