using API_2.Models;
using metiers.Models;
using Microsoft.EntityFrameworkCore;

namespace API_2.Repositories
{
    public class ArticleRepository : Repository<Article>, IArticleRepository
    {
        public ArticleRepository(ApplicationContext context) : base(context) { }

        public async Task<IEnumerable<Article>> GetByCategory(int categoryId)
        {
            return await _dbSet.Where(a => a.CategoryId == categoryId).ToListAsync();
        }

        public async Task<Article?> GetArticleWithCategoryAsync(int id)
        {
            return await _dbSet
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Article>> GetAllArticlesWithCategoryAsync()
        {
            return await _dbSet
                .Include(a => a.Category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetArticlesByIdsAsync(IEnumerable<int> articleIds)
        {
            return await _dbSet
                .Where(a => articleIds.Contains(a.Id))
                .ToListAsync();
        }
    }

}
