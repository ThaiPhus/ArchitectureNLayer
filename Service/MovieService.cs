using AutoMapper;
using _365InternDemoArchitectureNLayer.EF;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Interface.Repository;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Infrastructure;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Service
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IRepository<Tag> _tagRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<MovieService> _logger;
        private readonly AppDbContext _context;

        public MovieService(
            IMovieRepository movieRepository,
            IRepository<Tag> tagRepository,
            IMapper mapper,
            ILogger<MovieService> logger,
            AppDbContext context)
        {
            _movieRepository = movieRepository;
            _tagRepository = tagRepository;
            _mapper = mapper;
            _logger = logger;
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            var res = await _movieRepository.GetAllAsync();
            if (!res.Any())
            {
                _logger.LogInformation("No Movie items found");
            }
            return res;
        }

        public async Task<Movie?> GetMovieIdAsync(int id)
        {
            var res = await _movieRepository.GetByIDAsync(id);
            if (res == null)
            {
                _logger.LogInformation($"No Movie item with Id {id} found.");
            }
            return res;
        }

        public async Task CreateMovieAsync(CreateMovieRequest request)
        {
            // Bắt đầu Transaction
            await using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Map dữ liệu cơ bản
                    var movieToAdd = _mapper.Map<Movie>(request);
                    movieToAdd.CreatedAt = DateTime.Now;

                    // Xử lý quan hệ N-N (Tags)
                    if (request.TagIds != null && request.TagIds.Any())
                    {
                        foreach (var tagId in request.TagIds.Distinct())
                        {
                            var tag = await _tagRepository.GetByIDAsync(tagId);
                            if (tag != null)
                            {
                                movieToAdd.Tags.Add(tag);
                            }
                            
                        }
                    }

                    // CREATE & SAVE
                    await _movieRepository.CreateAsync(movieToAdd);
                    await _movieRepository.SaveChangeAsync();

                    //Commit
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    //Rollback
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Lỗi khi tạo Movie. Transaction đã Rollback.");
                    throw;
                }
            }
        }

        public async Task UpdateMovieAsync(int id, UpdateMovieRequest request)
        {
            // Bắt đầu Transaction
            await using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    
                    var movieToUpdate = await _movieRepository.GetByIdWithTagsAsync(id);
                    if (movieToUpdate != null)
                    {
                        // Map các trường đơn giản 
                        _mapper.Map(request, movieToUpdate);
                        movieToUpdate.UpdatedAt = DateTime.Now;

                        // Xử lý cập nhật quan hệ N-N (Tags)
                        // Chỉ cập nhật Tags nếu request.TagIds không phải là null
                        if (request.TagIds != null)
                        {
                            
                            movieToUpdate.Tags.Clear();

                            
                            foreach (var tagId in request.TagIds.Distinct())
                            {
                                var tag = await _tagRepository.GetByIDAsync(tagId);
                                if (tag != null)
                                {
                                    movieToUpdate.Tags.Add(tag);
                                }
                            }
                        }

                        // UPDATE & SAVE
                        _movieRepository.Update(movieToUpdate);
                        await _movieRepository.SaveChangeAsync();

                        // Commit
                        await transaction.CommitAsync();
                    }
                    else
                    {
                        _logger.LogInformation($"Không tìm thấy Movie với id {id} để cập nhật.");
                    }
                }
                catch (Exception ex)
                {
                    // Rollback nếu có lỗi
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, $"Lỗi khi cập nhật Movie {id}. Transaction đã Rollback.");
                    throw;
                }
            }
        }

        public async Task DeleteMovieAsync(int id)
        {
            // Bắt đầu Transaction
            await using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var data = await _movieRepository.GetByIDAsync(id);
                    if (data != null)
                    {
                        // DELETE & SAVE
                        _movieRepository.Delete(data);
                        await _movieRepository.SaveChangeAsync();

                        // Commit
                        await transaction.CommitAsync();
                    }
                    else
                    {
                        _logger.LogInformation($"Không tìm thấy item với id {id}");
                    }
                }
                catch (Exception ex)
                {
                    // Rollback
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, $"Lỗi khi xóa Movie {id}. Transaction đã Rollback.");
                    throw;
                }
            }
        }
    }
}