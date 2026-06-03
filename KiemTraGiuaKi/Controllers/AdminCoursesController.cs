using KiemTraGiuaKi.Models;
using KiemTraGiuaKi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KiemTraGiuaKi.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("admin/courses")]
    public class AdminCoursesController : Controller
    {
        private const long MaxImageSize = 5 * 1024 * 1024;
        private static readonly Dictionary<string, string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/gif"] = ".gif",
            ["image/webp"] = ".webp"
        };

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminCoursesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(course => course.Category)
                .OrderBy(course => course.Name)
                .ToListAsync();

            return View(courses);
        }

        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            return View(await BuildFormModelAsync());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            var image = await ResolveCourseImageAsync(model);
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            var course = new Course
            {
                Name = model.Name,
                Image = image,
                Credits = model.Credits,
                Lecturer = model.Lecturer,
                CategoryId = model.CategoryId
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm học phần thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var model = await BuildFormModelAsync(course);
            return View(model);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseFormViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            var image = await ResolveCourseImageAsync(model);
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryItemsAsync();
                return View(model);
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            course.Name = model.Name;
            course.Image = image;
            course.Credits = model.Credits;
            course.Lecturer = model.Lecturer;
            course.CategoryId = model.CategoryId;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật học phần thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses
                .Include(course => course.Category)
                .FirstOrDefaultAsync(course => course.Id == id);

            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost("delete/{id:int}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa học phần thành công.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<CourseFormViewModel> BuildFormModelAsync(Course? course = null)
        {
            return new CourseFormViewModel
            {
                Id = course?.Id ?? 0,
                Name = course?.Name ?? string.Empty,
                Image = course?.Image,
                Credits = course?.Credits ?? 3,
                Lecturer = course?.Lecturer ?? string.Empty,
                CategoryId = course?.CategoryId ?? 0,
                Categories = await GetCategoryItemsAsync()
            };
        }

        private async Task<List<SelectListItem>> GetCategoryItemsAsync()
        {
            return await _context.Categories
                .OrderBy(category => category.Name)
                .Select(category => new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.Name
                })
                .ToListAsync();
        }

        private async Task<string> ResolveCourseImageAsync(CourseFormViewModel model)
        {
            if (model.ImageUpload is { Length: > 0 })
            {
                return await SaveUploadedImageAsync(model.ImageUpload);
            }

            if (!string.IsNullOrWhiteSpace(model.PastedImageData))
            {
                var pastedImage = await SavePastedImageAsync(model.PastedImageData);
                if (!string.IsNullOrWhiteSpace(pastedImage))
                {
                    return pastedImage;
                }
            }

            return string.IsNullOrWhiteSpace(model.Image) ? "/images/course-placeholder.svg" : model.Image.Trim();
        }

        private async Task<string> SaveUploadedImageAsync(IFormFile image)
        {
            if (!AllowedImageTypes.TryGetValue(image.ContentType, out var extension))
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.ImageUpload), "Chi ho tro anh JPG, PNG, GIF hoac WEBP.");
                return string.Empty;
            }

            if (image.Length > MaxImageSize)
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.ImageUpload), "Dung luong anh khong duoc vuot qua 5 MB.");
                return string.Empty;
            }

            var uploadDirectory = Path.Combine(_environment.WebRootPath, "images", "uploads");
            Directory.CreateDirectory(uploadDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadDirectory, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return $"/images/uploads/{fileName}";
        }

        private async Task<string?> SavePastedImageAsync(string pastedImageData)
        {
            const string base64Marker = ";base64,";
            var markerIndex = pastedImageData.IndexOf(base64Marker, StringComparison.OrdinalIgnoreCase);
            if (!pastedImageData.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) || markerIndex < 0)
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.PastedImageData), "Du lieu anh da dan khong hop le.");
                return null;
            }

            var contentType = pastedImageData[5..markerIndex];
            if (!AllowedImageTypes.TryGetValue(contentType, out var extension))
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.PastedImageData), "Chi ho tro anh JPG, PNG, GIF hoac WEBP.");
                return null;
            }

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(pastedImageData[(markerIndex + base64Marker.Length)..]);
            }
            catch (FormatException)
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.PastedImageData), "Du lieu anh da dan khong hop le.");
                return null;
            }

            if (bytes.Length > MaxImageSize)
            {
                ModelState.AddModelError(nameof(CourseFormViewModel.PastedImageData), "Dung luong anh khong duoc vuot qua 5 MB.");
                return null;
            }

            var uploadDirectory = Path.Combine(_environment.WebRootPath, "images", "uploads");
            Directory.CreateDirectory(uploadDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadDirectory, fileName);

            await System.IO.File.WriteAllBytesAsync(filePath, bytes);

            return $"/images/uploads/{fileName}";
        }
    }
}
