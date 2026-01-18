using LiquorApp.Domain.Entities;

namespace LiquorApp.Application.Interfaces
{
    public interface IProductApiService
    {
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> SearchAsync(string term);
        Task<Product?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Product product);
        Task<bool> UpdateAsync(int id, Product product);
        Task<bool> DeleteAsync(int id);
    }
}
