using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Entities
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

      
        public string? Name { get; set; }

        // Navigation property: Một Tag có thể thuộc về nhiều Movies
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}