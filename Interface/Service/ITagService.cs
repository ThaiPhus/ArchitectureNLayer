using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Models;

namespace _365InternDemoArchitectureNLayer.Interface.Service
{
    public interface ITagService
    {
        Task<IEnumerable<Tag>> GetAllAsync();
        Task<Tag?> GetByIdAsync(int id);
        Task<Tag> CreateAsync(CreateTagRequest request);
        Task UpdateAsync(int id, UpdateTagRequest request);
        Task DeleteAsync(int id);
    }
}