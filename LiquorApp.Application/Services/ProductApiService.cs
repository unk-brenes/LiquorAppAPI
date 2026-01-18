using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using Newtonsoft.Json;
using System.Text;

namespace LiquorApp.Application.Services
{
    public class ProductApiService : IProductApiService
    {
        private readonly HttpClient _httpClient;

        public ProductApiService(HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri("http://localhost:5117/");
            _httpClient = httpClient;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("api/Inventory"); // Mapping Inventory to Products
            if (!response.IsSuccessStatusCode) return new List<Product>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Product>>(content) ?? new List<Product>();
        }

        public async Task<List<Product>> SearchAsync(string term)
        {
            var response = await _httpClient.GetAsync($"api/Inventory/search?term={term}");
            if (!response.IsSuccessStatusCode) return new List<Product>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Product>>(content) ?? new List<Product>();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Inventory/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Product>(content);
        }

        public async Task<bool> CreateAsync(Product product)
        {
            var json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Inventory", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Product product)
        {
            var json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/Inventory/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Inventory/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
