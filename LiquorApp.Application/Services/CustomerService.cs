using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using LiquorApp.Domain.Interfaces;

namespace LiquorApp.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ILiquorRepository _repository;

        public CustomerService(ILiquorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync() =>
            await _repository.GetAllCustomersAsync();

        public async Task<Customer?> GetByIdAsync(int id) =>
            await _repository.GetCustomerByIdAsync(id);

        public async Task CreateAsync(Customer customer) =>
            await _repository.AddCustomerAsync(customer);

        public async Task UpdateAsync(Customer customer) =>
            await _repository.UpdateCustomerAsync(customer);

        public async Task DeleteAsync(int id) =>
            await _repository.DeleteCustomerAsync(id);
    }
}
