using System.ComponentModel.DataAnnotations;

namespace metiers.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<CartItem> Items { get; set; } = new();
    }

}
