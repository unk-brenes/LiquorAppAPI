using LiquorApp.Domain.Entities;

namespace LiquorApp.Application.Interfaces
{
    public interface ICustomerApiService
    {
        Task<List<Customer>> GetAllAsync();
        Task<List<Customer>> SearchAsync(string term);
        Task<Customer?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(int id, Customer customer);
        Task<bool> DeleteAsync(int id);
    }
}
