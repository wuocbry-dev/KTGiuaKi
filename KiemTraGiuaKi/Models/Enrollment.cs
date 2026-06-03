using System.ComponentModel.DataAnnotations;

namespace KiemTraGiuaKi.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int CourseId { get; set; }

        public DateTime EnrollDate { get; set; } = DateTime.Now;

        public ApplicationUser? User { get; set; }

        public Course? Course { get; set; }
    }
}
