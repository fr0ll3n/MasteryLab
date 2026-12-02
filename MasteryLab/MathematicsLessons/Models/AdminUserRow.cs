using MathematicsLessons.Infrastructure.Data.Entities;

namespace MathematicsLessons.Models
{
    public class AdminUserRow
    {
        public User User { get; set; } = null!;
        public bool IsTeacher { get; set; }
        public bool IsAdmin { get; set; }
        public string Roles { get; set; } = "";
    }
}
