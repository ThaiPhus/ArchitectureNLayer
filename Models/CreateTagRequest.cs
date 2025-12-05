using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Models
{
    public class CreateTagRequest
    {
        [Required(ErrorMessage = "Tên thẻ là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên thẻ không được vượt quá 50 ký tự")]
        public string Name { get; set; }
    }
}