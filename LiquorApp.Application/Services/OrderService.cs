using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using LiquorApp.Domain.Interfaces;

namespace LiquorApp.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly ILiquorRepository _repository;

        public OrderService(ILiquorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Order>> GetAllAsync() =>
            await _repository.GetAllOrdersAsync();

        public async Task<Order?> GetByIdAsync(int id) =>
            await _repository.GetOrderByIdAsync(id);

        public async Task CreateAsync(Order order)
        {
            order.Status = OrderStatus.InProcess;
            order.OrderDate = DateTime.Now;
            order.CalculateTotal();
            order.ApplyDiscount();
            await _repository.AddOrderAsync(order);
        }

        public async Task UpdateAsync(Order order)
        {
            await _repository.UpdateOrderAsync(order);
        }

        public async Task DeleteAsync(int id) =>
            await _repository.DeleteOrderAsync(id);

        public async Task<IEnumerable<Order>> SearchAsync(string term)
        {
            var all = await _repository.GetAllOrdersAsync();
            return all.Where(p => 
                p.Id.ToString().Contains(term) || 
                p.Status.ToString().Contains(term, StringComparison.OrdinalIgnoreCase));
        }
    }
}
