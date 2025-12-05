using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Models
{
    public class UpdateMovieRequest
    {
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public int? CategoryId { get; set; }

        // Danh sách các ID của Tag (nếu là null, nghĩa là không cập nhật Tags)
        public List<int>? TagIds { get; set; }
    }
}