using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using Newtonsoft.Json;
using System.Text;

namespace LiquorApp.Application.Services
{
    public class OrderApiService : IOrderApiService
    {
        private readonly HttpClient _httpClient;

        public OrderApiService(HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri("http://localhost:5117/");
            _httpClient = httpClient;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("api/Order");
            if (!response.IsSuccessStatusCode) return new List<Order>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Order>>(content) ?? new List<Order>();
        }

        public async Task<List<Order>> SearchAsync(string term)
        {
            var response = await _httpClient.GetAsync($"api/Order/search?term={term}");
            if (!response.IsSuccessStatusCode) return new List<Order>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Order>>(content) ?? new List<Order>();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Order/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Order>(content);
        }

        public async Task<bool> CreateAsync(Order order)
        {
            var json = JsonConvert.SerializeObject(order);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Order", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Order order)
        {
            var json = JsonConvert.SerializeObject(order);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/Order/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Order/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
