namespace MathematicsLessons.Models
{
    /// Simple DTO for billing list (not an EF entity).
    public class BillingRow
    {
        public DateTime Date { get; set; }
        public string Kind { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string Status { get; set; } = "";
    }
}
