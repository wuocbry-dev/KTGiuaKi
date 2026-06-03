using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KiemTraGiuaKi.Models
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            foreach (var role in new[] { "ADMIN", "STUDENT" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@gmail.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "ADMIN");
            }

            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Lập trình" },
                    new Category { Name = "Cơ sở dữ liệu" },
                    new Category { Name = "Mạng máy tính" },
                    new Category { Name = "Kỹ năng mềm" }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Courses.AnyAsync())
            {
                var programmingId = await context.Categories.Where(c => c.Name == "Lập trình").Select(c => c.Id).FirstAsync();
                var databaseId = await context.Categories.Where(c => c.Name == "Cơ sở dữ liệu").Select(c => c.Id).FirstAsync();
                var networkId = await context.Categories.Where(c => c.Name == "Mạng máy tính").Select(c => c.Id).FirstAsync();
                var softSkillId = await context.Categories.Where(c => c.Name == "Kỹ năng mềm").Select(c => c.Id).FirstAsync();

                context.Courses.AddRange(
                    new Course { Name = "ASP.NET Core MVC", Credits = 3, Lecturer = "Nguyễn Văn A", CategoryId = programmingId, Image = "/images/courses/course-1.svg" },
                    new Course { Name = "Entity Framework Core", Credits = 3, Lecturer = "Trần Thị B", CategoryId = programmingId, Image = "/images/courses/course-2.svg" },
                    new Course { Name = "SQL Server Cơ Bản", Credits = 3, Lecturer = "Lê Văn C", CategoryId = databaseId, Image = "/images/courses/course-3.svg" },
                    new Course { Name = "Thiết Kế Cơ Sở Dữ Liệu", Credits = 3, Lecturer = "Phạm Thị D", CategoryId = databaseId, Image = "/images/courses/course-4.svg" },
                    new Course { Name = "Mạng Máy Tính", Credits = 2, Lecturer = "Hoàng Văn E", CategoryId = networkId, Image = "/images/courses/course-5.svg" },
                    new Course { Name = "Bảo Mật Ứng Dụng Web", Credits = 3, Lecturer = "Đỗ Thị F", CategoryId = networkId, Image = "/images/courses/course-6.svg" },
                    new Course { Name = "Kỹ Năng Làm Việc Nhóm", Credits = 2, Lecturer = "Vũ Văn G", CategoryId = softSkillId, Image = "/images/courses/course-7.svg" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
