using API_2.Models;
using metiers.Models;
using Microsoft.EntityFrameworkCore;

namespace API_2.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationContext context) : base(context) { }

        public async Task<Category?> GetCategoryWithArticlesAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Articles)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesWithArticlesAsync()
        {
            return await _dbSet
                .Include(c => c.Articles)
                .ToListAsync();
        }
    }
}