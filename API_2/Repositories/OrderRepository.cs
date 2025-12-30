using API_2.Models;
using metiers.Models;
using Microsoft.EntityFrameworkCore;

namespace API_2.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationContext context) : base(context) { }

        public async Task<IEnumerable<Order>> GetOrdersByUser(string userId)
        {
            return await _dbSet
                .Include(o => o.Items)
                .ThenInclude(i => i.Article)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithItemsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.Items)
                .ThenInclude(i => i.Article)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersWithItemsAsync()
        {
            return await _dbSet
                .Include(o => o.Items)
                .ThenInclude(i => i.Article)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }
    }

}
