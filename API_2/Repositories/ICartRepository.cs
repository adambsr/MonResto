using metiers.Models;

namespace API_2.Repositories
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetUserCart(string userId);
    }

}
