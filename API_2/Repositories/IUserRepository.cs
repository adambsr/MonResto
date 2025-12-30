using API_2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API_2.Repositories
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<bool> DeleteUserAsync(string id);
        Task<bool> UpdateUserAsync(ApplicationUser user);
    }
}
