using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Models
{
    public class CreateMovieRequest
    {
        [Required]
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime ReleaseDate { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // Danh sách các ID của Tag
        public List<int>? TagIds { get; set; }
    }
}