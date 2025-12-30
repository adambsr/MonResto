using System.Net.Http.Json;
using metiers.DTO;
using Microsoft.AspNetCore.Components.Forms;

namespace Front.Services
{
    public class ArticleService
    {
        private readonly HttpClient httpClient;

        public ArticleService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<ArticleDto>> GetArticles()
        {
            return await httpClient.GetFromJsonAsync<List<ArticleDto>>("/api/Article");
        }

        public async Task<ArticleDto> GetArticle(int id)
        {
            return await httpClient.GetFromJsonAsync<ArticleDto>($"/api/Article/{id}");
        }

        public async Task<ArticleDto?> CreateArticle(ArticleCreateDto article, IBrowserFile? imageFile = null)
        {
            using var content = new MultipartFormDataContent();
            
            content.Add(new StringContent(article.Name ?? ""), "Name");
            content.Add(new StringContent(article.Description ?? ""), "Description");
            content.Add(new StringContent(article.Price.ToString()), "Price");
            content.Add(new StringContent(article.CategoryId.ToString()), "CategoryId");
            
            if (!string.IsNullOrEmpty(article.ImageUrl))
            {
                content.Add(new StringContent(article.ImageUrl), "ImageUrl");
            }

            if (imageFile != null)
            {
                var fileContent = new StreamContent(imageFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)); // 10MB max
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType);
                content.Add(fileContent, "imageFile", imageFile.Name);
            }

            var result = await httpClient.PostAsync("/api/Article", content);
            result.EnsureSuccessStatusCode();
            return await result.Content.ReadFromJsonAsync<ArticleDto>();
        }

        public async Task<bool> DeleteArticle(int id)
        {
            var result = await httpClient.DeleteAsync($"/api/Article/{id}");
            if (result.IsSuccessStatusCode) return true;
            return false;
        }

        public async Task<bool> UpdateArticle(int id, ArticleUpdateDto article, IBrowserFile? imageFile = null)
        {
            using var content = new MultipartFormDataContent();
            
            content.Add(new StringContent(article.Name ?? ""), "Name");
            content.Add(new StringContent(article.Description ?? ""), "Description");
            content.Add(new StringContent(article.Price.ToString()), "Price");
            content.Add(new StringContent(article.CategoryId.ToString()), "CategoryId");
            
            if (!string.IsNullOrEmpty(article.ImageUrl))
            {
                content.Add(new StringContent(article.ImageUrl), "ImageUrl");
            }

            if (imageFile != null)
            {
                var fileContent = new StreamContent(imageFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)); // 10MB max
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType);
                content.Add(fileContent, "imageFile", imageFile.Name);
            }

            var result = await httpClient.PutAsync($"/api/Article/{id}", content);
            return result.IsSuccessStatusCode;
        }
    }
}
