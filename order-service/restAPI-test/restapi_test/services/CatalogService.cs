using restAPI_test.Models;
using System.Net.Http.Json;

namespace restAPI_test.Services
{
    public class CatalogService
    {
        private readonly HttpClient _httpClient;
        private readonly string _catalogBaseUrl;

        public CatalogService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _catalogBaseUrl = configuration["CatalogServiceUrl"] ?? "http://localhost:8080";
        }

        public async Task<ProductDto?> GetProductById(int productId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_catalogBaseUrl}/api/products/{productId}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ProductDto>();
            }
            catch (HttpRequestException)
            {
                throw new ServiceUnavailableException("Le service Catalogue est indisponible.");
            }
        }

        public async Task UpdateProductStock(int productId, int newStock)
        {
            try
            {
                var payload = new { stock = newStock };
                var response = await _httpClient.PutAsJsonAsync(
                    $"{_catalogBaseUrl}/api/products/{productId}/stock", payload);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException)
            {
                throw new ServiceUnavailableException("Le service Catalogue est indisponible.");
            }
        }
    }

    public class ServiceUnavailableException : Exception
    {
        public ServiceUnavailableException(string message) : base(message) { }
    }
}