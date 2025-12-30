using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class NewUserDTO
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string? Role { get; set; }

        [Required]
        public string FullName { get; set; }
    }

}
