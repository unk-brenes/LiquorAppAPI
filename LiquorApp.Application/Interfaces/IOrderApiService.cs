using LiquorApp.Domain.Entities;

namespace LiquorApp.Application.Interfaces
{
    public interface IOrderApiService
    {
        Task<List<Order>> GetAllAsync();
        Task<List<Order>> SearchAsync(string term);
        Task<Order?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Order order);
        Task<bool> UpdateAsync(int id, Order order);
        Task<bool> DeleteAsync(int id);
    }
}
