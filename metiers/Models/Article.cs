using System.ComponentModel.DataAnnotations;

namespace metiers.Models
{
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        // FK Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }

}
