using API_2.Models;
using metiers.Models;
using Microsoft.EntityFrameworkCore;

namespace API_2.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        public CartRepository(ApplicationContext context) : base(context) { }

        public async Task<Cart?> GetUserCart(string userId)
        {
            return await _dbSet.Include(c => c.Items).ThenInclude(i => i.Article).FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }

}
