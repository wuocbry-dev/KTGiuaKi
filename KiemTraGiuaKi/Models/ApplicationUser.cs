using Microsoft.AspNetCore.Identity;

namespace KiemTraGiuaKi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
