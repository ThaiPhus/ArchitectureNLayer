using System.ComponentModel.DataAnnotations;

namespace _365InternDemoArchitectureNLayer.Entities
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

       
        public string Name { get; set; }

        // Navigation property: Một Category có nhiều Movies
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}