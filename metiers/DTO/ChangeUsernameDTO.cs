using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class ChangeUsernameDTO
    {
        [Required]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters long")]
        [MaxLength(50, ErrorMessage = "Username must be at most 50 characters long")]
        public string NewUsername { get; set; } = string.Empty;
    }
}

