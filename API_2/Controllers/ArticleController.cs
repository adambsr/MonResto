using metiers.DTO;
using metiers.Models;
using API_2.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleController : ControllerBase
    {
        private readonly IArticleRepository repo;
        private readonly IWebHostEnvironment environment;
        private const string UploadsFolder = "uploads/images";

        public ArticleController(IArticleRepository repo, IWebHostEnvironment environment)
        {
            this.repo = repo;
            this.environment = environment;
        }

        private async Task<string?> SaveImageFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                return null;

            // Create uploads directory if it doesn't exist
            var uploadsPath = Path.Combine(environment.WebRootPath ?? environment.ContentRootPath, UploadsFolder);
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return URL path (relative to API base URL)
            return $"/{UploadsFolder}/{fileName}";
        }

        private void DeleteImageFile(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith($"/{UploadsFolder}/"))
                return;

            try
            {
                var fileName = Path.GetFileName(imageUrl);
                var filePath = Path.Combine(environment.WebRootPath ?? environment.ContentRootPath, UploadsFolder, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch
            {
                // Ignore deletion errors
            }
        }

        // ---------------------- GET ALL ----------------------
        [HttpGet]
        [Authorize] // All logged-in users can see articles
        public async Task<IActionResult> GetArticles()
        {
            var articles = await repo.GetAllArticlesWithCategoryAsync();
            var articleDtos = articles.Select(a => new ArticleDto
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                Price = a.Price,
                ImageUrl = a.ImageUrl,
                CategoryId = a.CategoryId,
                CategoryName = a.Category?.Name
            });
            return Ok(articleDtos);
        }

        // ---------------------- GET BY ID ----------------------
        [HttpGet("{id}")]
        [Authorize] // All logged-in users can see article details
        public async Task<IActionResult> GetArticleById(int id)
        {
            var article = await repo.GetArticleWithCategoryAsync(id);
            if (article == null) return NotFound();

            var articleDto = new ArticleDto
            {
                Id = article.Id,
                Name = article.Name,
                Description = article.Description,
                Price = article.Price,
                ImageUrl = article.ImageUrl,
                CategoryId = article.CategoryId,
                CategoryName = article.Category?.Name
            };

            return Ok(articleDto);
        }

        // ---------------------- CREATE ----------------------
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateArticle([FromForm] ArticleCreateDto dto, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Handle file upload
            string? imageUrl = null;
            if (imageFile != null && imageFile.Length > 0)
            {
                imageUrl = await SaveImageFile(imageFile);
                if (imageUrl == null)
                    return BadRequest("Invalid image file. Allowed formats: JPG, JPEG, PNG, GIF, WEBP");
            }
            else if (!string.IsNullOrEmpty(dto.ImageUrl))
            {
                // Use provided URL if no file uploaded
                imageUrl = dto.ImageUrl;
            }

            // Map DTO → Entity
            var newArticle = new Article
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                ImageUrl = imageUrl
            };

            await repo.AddAsync(newArticle);
            await repo.SaveChangesAsync();

            // Reload with category to return complete DTO
            var createdArticle = await repo.GetArticleWithCategoryAsync(newArticle.Id);
            var articleDto = new ArticleDto
            {
                Id = createdArticle!.Id,
                Name = createdArticle.Name,
                Description = createdArticle.Description,
                Price = createdArticle.Price,
                ImageUrl = createdArticle.ImageUrl,
                CategoryId = createdArticle.CategoryId,
                CategoryName = createdArticle.Category?.Name
            };

            return CreatedAtAction(nameof(GetArticleById),
                new { id = articleDto.Id },
                articleDto);
        }

        // ---------------------- UPDATE ----------------------
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateArticle(int id, [FromForm] ArticleUpdateDto dto, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await repo.GetArticleWithCategoryAsync(id);
            if (existing == null)
                return NotFound("Article not found!");

            // Handle file upload - if new file is uploaded, replace old one
            if (imageFile != null && imageFile.Length > 0)
            {
                // Delete old image if it was an uploaded file
                if (!string.IsNullOrEmpty(existing.ImageUrl) && existing.ImageUrl.StartsWith($"/{UploadsFolder}/"))
                {
                    DeleteImageFile(existing.ImageUrl);
                }

                var newImageUrl = await SaveImageFile(imageFile);
                if (newImageUrl == null)
                    return BadRequest("Invalid image file. Allowed formats: JPG, JPEG, PNG, GIF, WEBP");
                
                existing.ImageUrl = newImageUrl;
            }
            else if (!string.IsNullOrEmpty(dto.ImageUrl))
            {
                // If URL is provided and different from existing, update it
                // Only delete old file if it was an uploaded file
                if (existing.ImageUrl != dto.ImageUrl && 
                    !string.IsNullOrEmpty(existing.ImageUrl) && 
                    existing.ImageUrl.StartsWith($"/{UploadsFolder}/"))
                {
                    DeleteImageFile(existing.ImageUrl);
                }
                existing.ImageUrl = dto.ImageUrl;
            }

            // Map DTO → Existing Entity
            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.CategoryId = dto.CategoryId;

            repo.Update(existing);
            await repo.SaveChangesAsync();

            return NoContent();
        }


        // ---------------------- DELETE ----------------------
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only Admin can delete
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Delete associated image file if it was uploaded
            if (!string.IsNullOrEmpty(existing.ImageUrl) && existing.ImageUrl.StartsWith($"/{UploadsFolder}/"))
            {
                DeleteImageFile(existing.ImageUrl);
            }

            repo.Delete(existing);
            await repo.SaveChangesAsync();

            return NoContent();
        }
    }
}
