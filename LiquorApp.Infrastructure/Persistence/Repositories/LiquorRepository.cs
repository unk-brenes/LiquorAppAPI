using LiquorApp.Domain.Entities;
using LiquorApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LiquorApp.Infrastructure.Persistence.Repositories
{
    public class LiquorRepository : ILiquorRepository
    {
        private readonly LiquorDbContext _context;

        public LiquorRepository(LiquorDbContext context)
        {
            _context = context;
        }

        // Customers
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync() => 
            await _context.Customers.ToListAsync();

        public async Task<Customer?> GetCustomerByIdAsync(int id) => 
            await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        // Products
        public async Task<IEnumerable<Product>> GetAllProductsAsync() => 
            await _context.Products.ToListAsync();

        public async Task<Product?> GetProductByIdAsync(int id) => 
            await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public async Task AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        // Orders
        public async Task<IEnumerable<Order>> GetAllOrdersAsync() => 
            await _context.Orders.ToListAsync();
            
        public async Task<Order?> GetOrderByIdAsync(int id) => 
            await _context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);

        public async Task AddOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}
