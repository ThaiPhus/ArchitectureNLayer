using Azure;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _365InternDemoArchitectureNLayer.Entities
{
    [Table("Movies")]
    public class Movie
    {
        [Key]
        public int ID { get; set; }

        
        public string? Title { get; set; }

      
        public string? Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Quan hệ 1-Nhiều (với Category)
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // Quan hệ N-Nhiều (với Tag)
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}