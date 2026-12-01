using FrontEnd.DTOs;

namespace FrontEnd.Services
{
    public class AuthorService
    {
        private readonly HttpClient _httpClient;

        public AuthorService(
            HttpClient httpClient
            )
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("api/Author");

            if (!response.IsSuccessStatusCode)
            {
                return Enumerable.Empty<AuthorDto>();
            }

            return await response.Content.ReadFromJsonAsync<IEnumerable<AuthorDto>>()
                   ?? Enumerable.Empty<AuthorDto>();
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Author/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthorDto>();
        }


        public Task<(bool Success, string Message)> CreateAsync(CreateAuthorDto dto)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Post, "api/Author", dto,
                "Autor registrado correctamente.");
        }

        public Task<(bool Success, string Message)> UpdateAsync(int id, CreateAuthorDto dto)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Put, $"api/Author/{id}", dto,
                "Autor actualizado correctamente.");
        }

        public Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            return CatalogMutationResponse.SendAsync(
                _httpClient, HttpMethod.Delete, $"api/Author/{id}", null,
                "Autor eliminado correctamente.");
        }
    }
}
