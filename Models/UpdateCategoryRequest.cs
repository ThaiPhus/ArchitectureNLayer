using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Models
{
    public class UpdateCategoryRequest
    {
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        public string Name { get; set; }
    }
}