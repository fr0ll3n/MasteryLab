namespace MathematicsLessons.Models
{
    public class PendingBookDto
    {
        public DateTime Date { get; set; }
        public int PlanId { get; set; }
        public string TeacherId { get; set; } = "";
        public string? Notes { get; set; }
        public decimal Price { get; set; }
        public string PlanName { get; set; } = "";
        public int DurationMinutes { get; set; }
    }
}
