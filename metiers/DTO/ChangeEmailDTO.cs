using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class ChangeEmailDTO
    {
        [Required]
        [EmailAddress]
        public string NewEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

