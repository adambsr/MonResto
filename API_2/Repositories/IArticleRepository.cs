using metiers.Models;

namespace API_2.Repositories
{
    public interface IArticleRepository : IRepository<Article>
    {
        Task<IEnumerable<Article>> GetByCategory(int categoryId);
        Task<Article?> GetArticleWithCategoryAsync(int id);
        Task<IEnumerable<Article>> GetAllArticlesWithCategoryAsync();
        Task<IEnumerable<Article>> GetArticlesByIdsAsync(IEnumerable<int> articleIds);
    }

}
