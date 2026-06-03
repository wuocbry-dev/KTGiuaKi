using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KiemTraGiuaKi.ViewModels
{
    public class CourseFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên học phần.")]
        [StringLength(200)]
        [Display(Name = "Tên học phần")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Hình ảnh")]
        public string? Image { get; set; }

        [Display(Name = "Tai anh len")]
        public IFormFile? ImageUpload { get; set; }

        public string? PastedImageData { get; set; }

        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10.")]
        [Display(Name = "Số tín chỉ")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giảng viên.")]
        [StringLength(150)]
        [Display(Name = "Giảng viên")]
        public string Lecturer { get; set; } = string.Empty;

        [Display(Name = "Danh mục")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
        public int CategoryId { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();
    }
}
