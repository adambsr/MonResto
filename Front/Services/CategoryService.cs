using metiers.DTO;
using System.Net.Http.Json;

namespace Front.Services
{
    public class CategoryService
    {
        private readonly HttpClient httpClient;

        public CategoryService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<List<CategoryDto>> GetCategories()
        {
            return await httpClient.GetFromJsonAsync<List<CategoryDto>>("/api/Category");
        }

        public async Task<CategoryDto> GetCategory(int id)
        {
            return await httpClient.GetFromJsonAsync<CategoryDto>($"/api/Category/{id}");
        }

        public async Task<CategoryDto> CreateCategory(CategoryCreateDto category)
        {
            var result = await httpClient.PostAsJsonAsync<CategoryCreateDto>("/api/Category", category);
            result.EnsureSuccessStatusCode();
            return await result.Content.ReadFromJsonAsync<CategoryDto>();
        }

        public async Task<bool> DeleteCategory(int id)
        {
            var result = await httpClient.DeleteAsync($"/api/Category/{id}");
            if (result.IsSuccessStatusCode) return true;
            return false;
        }

        public async Task<bool> UpdateCategory(int id, CategoryUpdateDto category)
        {
            var result = await httpClient.PutAsJsonAsync<CategoryUpdateDto>($"/api/Category/{id}", category);
            if (result.IsSuccessStatusCode) return true;
            return false;
        }
    }
}
