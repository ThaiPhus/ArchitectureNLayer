using AutoMapper;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Interface.Repository;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Service // Namespace Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _categoryRepository.GetByIDAsync(id);
        }

        public async Task<Category> CreateAsync(CreateCategoryRequest request)
        {
            try
            {
                var category = _mapper.Map<Category>(request);
                await _categoryRepository.CreateAsync(category);
                await _categoryRepository.SaveChangeAsync();
                return category;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo Category");
                throw;
            }
        }

        public async Task UpdateAsync(int id, UpdateCategoryRequest request)
        {
            try
            {
                var category = await _categoryRepository.GetByIDAsync(id);
                if (category != null)
                {
                    _mapper.Map(request, category);
                    _categoryRepository.Update(category);
                    await _categoryRepository.SaveChangeAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi cập nhật Category {id}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIDAsync(id);
                if (category != null)
                {
                    _categoryRepository.Delete(category);
                    await _categoryRepository.SaveChangeAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xóa Category {id}. Có thể do ràng buộc khóa ngoại.");
                throw; // Ném lỗi để Controller xử lý (ví dụ: đang có phim thuộc category này)
            }
        }
    }
}