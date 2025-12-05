using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Infrastructure;

namespace _365InternDemoArchitectureNLayer.Interface.Repository
{
    public interface IMovieRepository : IRepository<Movie>
    {
        // Thêm phương thức này để lấy Movie cùng với danh sách Tags
        Task<Movie?> GetByIdWithTagsAsync(int id);
    }
}