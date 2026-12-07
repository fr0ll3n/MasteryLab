namespace MathematicsLessons.Models;

public class ClassroomPage
{
    public List<LevelBlock> Levels { get; set; } = new();
    public bool IsSubscribed { get; set; }
    public int TotalCompleted { get; set; }
    public int TotalLessons { get; set; }
    public string? SearchQuery { get; set; }
    public List<SearchHit> SearchHits { get; set; } = new();
}