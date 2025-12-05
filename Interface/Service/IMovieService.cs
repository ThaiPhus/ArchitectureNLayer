using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Interface.Service
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetMovieIdAsync(int id);
        Task CreateMovieAsync(CreateMovieRequest request);
        Task UpdateMovieAsync(int id, UpdateMovieRequest request);
        Task DeleteMovieAsync(int id);
    }
}