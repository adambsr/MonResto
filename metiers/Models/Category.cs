using System.ComponentModel.DataAnnotations;

namespace metiers.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }

        public List<Article> Articles { get; set; } = new();
    }

}
