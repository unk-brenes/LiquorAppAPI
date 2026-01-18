using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using Newtonsoft.Json;
using System.Text;

namespace LiquorApp.Application.Services
{
    public class CustomerApiService : ICustomerApiService
    {
        private readonly HttpClient _httpClient;

        public CustomerApiService(HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri("http://localhost:5117/");
            _httpClient = httpClient;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("api/Customer");
            if (!response.IsSuccessStatusCode) return new List<Customer>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Customer>>(content) ?? new List<Customer>();
        }

        public async Task<List<Customer>> SearchAsync(string term)
        {
            var response = await _httpClient.GetAsync($"api/Customer/search?term={term}");
            if (!response.IsSuccessStatusCode) return new List<Customer>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Customer>>(content) ?? new List<Customer>();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Customer/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Customer>(content);
        }

        public async Task<bool> CreateAsync(Customer customer)
        {
            var json = JsonConvert.SerializeObject(customer);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Customer", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Customer customer)
        {
            var json = JsonConvert.SerializeObject(customer);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/Customer/{id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Customer/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
