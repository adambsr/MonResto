using Microsoft.AspNetCore.Identity;
using metiers.Models;

namespace API_2.Models
{
    // This class is not obligatory, we only add it to add new attributes aside from the default ones
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public Cart? Cart { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
