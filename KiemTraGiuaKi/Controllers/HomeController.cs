using KiemTraGiuaKi.Models;
using KiemTraGiuaKi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace KiemTraGiuaKi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private const int PageSize = 5;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            if (page < 1) page = 1;

            var query = _context.Courses
                .Include(course => course.Category)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(course => course.Name.Contains(search));
            }

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var courses = await query
                .OrderBy(course => course.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var model = new CourseListViewModel
            {
                Courses = courses,
                Search = search,
                PageIndex = page,
                TotalPages = totalPages
            };

            return View("Index", model);
        }

        [AllowAnonymous]
        [Route("courses")]
        public Task<IActionResult> Courses(string? search, int page = 1) => Index(search, page);

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
