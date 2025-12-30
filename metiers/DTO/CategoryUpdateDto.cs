using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class CategoryUpdateDto
    {
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }

}
