using metiers.Models;

namespace API_2.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<Category?> GetCategoryWithArticlesAsync(int id);
        Task<IEnumerable<Category>> GetAllCategoriesWithArticlesAsync();
    }
}