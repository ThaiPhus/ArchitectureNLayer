using _365InternDemoArchitectureNLayer.EF;
using _365InternDemoArchitectureNLayer.Entities;
using _365InternDemoArchitectureNLayer.Infrastructure;
using _365InternDemoArchitectureNLayer.Interface.Repository;

namespace _365InternDemoArchitectureNLayer.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}