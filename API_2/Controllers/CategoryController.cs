using metiers.DTO;
using metiers.Models;
using API_2.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repo;

        public CategoryController(ICategoryRepository repo)
        {
            _repo = repo;
        }

        // ---------------------- GET ALL ----------------------
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            // Use the method that includes articles
            var categories = await _repo.GetAllCategoriesWithArticlesAsync();

            // Map to DTOs WITH articles
            var categoryDtos = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Articles = c.Articles?.Select(a => new ArticleDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Price = a.Price,
                    ImageUrl = a.ImageUrl,
                    CategoryId = a.CategoryId,
                    CategoryName = c.Name
                }).ToList()
            });

            return Ok(categoryDtos);
        }

        // ---------------------- GET BY ID ----------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            // FIXED: Use GetCategoryWithArticlesAsync instead of GetByIdAsync
            var category = await _repo.GetCategoryWithArticlesAsync(id);

            if (category == null)
                return NotFound();

            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Articles = category.Articles?.Select(a => new ArticleDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Price = a.Price,
                    ImageUrl = a.ImageUrl,
                    CategoryId = a.CategoryId,
                    CategoryName = category.Name // Just the name
                }).ToList()
            };

            return Ok(categoryDto);
        }

        // ---------------------- CREATE ----------------------
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _repo.AddAsync(category);
            await _repo.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id, // FIXED: was CategoryId
                Name = category.Name,
                Description = category.Description
            };

            // FIXED: Changed GetCategoryById to GetCategory (match the method name above)
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, result);
        }

        // ---------------------- UPDATE ----------------------
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return NotFound("Category not found.");

            existing.Name = dto.Name;
            existing.Description = dto.Description;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();

            return NoContent();
        }

        // ---------------------- DELETE ----------------------
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only Admin can delete
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return NotFound("Category not found.");

            _repo.Delete(existing);
            await _repo.SaveChangesAsync();

            return NoContent();
        }
    }
}