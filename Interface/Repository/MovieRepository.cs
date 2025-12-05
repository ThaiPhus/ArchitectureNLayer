using Microsoft.EntityFrameworkCore;
using _365InternDemoArchitectureNLayer.EF;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Infrastructure;
using _365InternDemoArchitectureNLayer.Interface.Repository;

namespace _365InternDemoArchitectureNLayer.Repository
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        // Cần DbContext cụ thể để dùng Include
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Movie?> GetByIdWithTagsAsync(int id)
        {
            // Dùng _context để truy cập DbSet<Movie> và dùng Include
            return await _context.Movies
                                 .Include(m => m.Tags)
                                 .FirstOrDefaultAsync(m => m.ID == id);
        }
    }
}