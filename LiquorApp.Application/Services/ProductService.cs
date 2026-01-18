using LiquorApp.Application.Interfaces;
using LiquorApp.Domain.Entities;
using LiquorApp.Domain.Interfaces;

namespace LiquorApp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ILiquorRepository _repository;

        public ProductService(ILiquorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await _repository.GetAllProductsAsync();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _repository.GetProductByIdAsync(id);

        public async Task CreateAsync(Product product)
        {
            product.SetPrice();
            await _repository.AddProductAsync(product);
        }

        public async Task UpdateAsync(Product product)
        {
            product.SetPrice();
            await _repository.UpdateProductAsync(product);
        }

        public async Task DeleteAsync(int id) =>
            await _repository.DeleteProductAsync(id);

        public async Task<IEnumerable<Product>> SearchAsync(string term)
        {
            var all = await _repository.GetAllProductsAsync();
            return all.Where(a => 
                a.LiquorType.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) || 
                a.Id.ToString().Contains(term));
        }
    }
}
