using AutoMapper;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Interface.Repository;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Service
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TagService> _logger;

        public TagService(ITagRepository tagRepository, IMapper mapper, ILogger<TagService> logger)
        {
            _tagRepository = tagRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<Tag>> GetAllAsync()
        {
            return await _tagRepository.GetAllAsync();
        }

        public async Task<Tag?> GetByIdAsync(int id)
        {
            return await _tagRepository.GetByIDAsync(id);
        }

        public async Task<Tag> CreateAsync(CreateTagRequest request)
        {
            try
            {
                var tag = _mapper.Map<Tag>(request);
                await _tagRepository.CreateAsync(tag);
                await _tagRepository.SaveChangeAsync();
                return tag;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo Tag");
                throw;
            }
        }

        public async Task UpdateAsync(int id, UpdateTagRequest request)
        {
            try
            {
                var tag = await _tagRepository.GetByIDAsync(id);
                if (tag != null)
                {
                    _mapper.Map(request, tag);
                    _tagRepository.Update(tag);
                    await _tagRepository.SaveChangeAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi cập nhật Tag {id}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var tag = await _tagRepository.GetByIDAsync(id);
                if (tag != null)
                {
                    _tagRepository.Delete(tag);
                    await _tagRepository.SaveChangeAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Lỗi khi xóa Tag {id}");
                throw;
            }
        }
    }
}