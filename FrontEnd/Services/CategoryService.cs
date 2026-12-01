using FrontEnd.DTOs;

namespace FrontEnd.Services
{
    public class CategoryService
    {
        private readonly HttpClient _httpClient;
        public CategoryService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("api/Category");

            if (!response.IsSuccessStatusCode)
            {
                return Enumerable.Empty<CategoryDto>();
            }

            return await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>()
                    ?? Enumerable.Empty<CategoryDto>();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Category/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<CategoryDto>();

        }
        public Task<(bool Success, string Message)> CreateAsync(CreateCategoryDto dto)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Post, "api/Category", dto,
                "Categoría registrada correctamente.");
        }

        public Task<(bool Success, string Message)> UpdateAsync(int id, CreateCategoryDto dto)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Put, $"api/Category/{id}", dto,
                "Categoría actualizada correctamente.");
        }

        public Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Delete, $"api/Category/{id}", null,
                "Categoría eliminada correctamente.");
        }
    }
}
