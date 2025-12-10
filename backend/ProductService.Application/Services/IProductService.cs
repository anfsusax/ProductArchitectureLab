using ProductService.Domain.Entities;

namespace ProductService.Application.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(Guid id);
        Task InvalidateCacheAsync(int id);
    }
}
