using KiemTraGiuaKi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiemTraGiuaKi.Controllers
{
    [Authorize(Roles = "STUDENT")]
    [Route("enroll")]
    public class EnrollController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnrollController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost("course/{courseId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Course(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId)) return Challenge();

            var courseExists = await _context.Courses.AnyAsync(course => course.Id == courseId);
            if (!courseExists) return NotFound();

            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId);

            if (alreadyEnrolled)
            {
                TempData["Error"] = "Bạn đã đăng ký học phần này rồi.";
                return RedirectToAction("Index", "Home");
            }

            _context.Enrollments.Add(new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrollDate = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký học phần thành công.";
            return RedirectToAction(nameof(MyCourses));
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId)) return Challenge();

            var enrollments = await _context.Enrollments
                .Include(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Category)
                .Where(enrollment => enrollment.UserId == userId)
                .OrderByDescending(enrollment => enrollment.EnrollDate)
                .ToListAsync();

            return View(enrollments);
        }

        [HttpPost("cancel/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId)) return Challenge();

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(enrollment => enrollment.Id == id && enrollment.UserId == userId);

            if (enrollment == null) return NotFound();

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hủy đăng ký học phần thành công.";
            return RedirectToAction(nameof(MyCourses));
        }
    }
}
