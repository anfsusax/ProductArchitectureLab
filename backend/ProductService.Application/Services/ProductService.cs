using ProductService.Domain.Entities;

namespace ProductService.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductCacheStore _cache;
        private readonly IPRoductRepository _repo;

        public ProductService(ProductCacheStore cache, IPRoductRepository repo)
        {
            this._cache = cache;
            _repo = repo;
        }

        public Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Product> GetProductByIdAsync(Guid id)
        {
            //tenta buscar no cache
            var fromCache = _cache.GetAsync(id);
            if (fromCache is not null)
            {
                return fromCache; //retorna do cache HIT
            }
            //se nao tiver no cache, busca no repositorio
            var fromDb = _repo.GetByIdAsync(id);

            //Atualiza o cache
            if (fromDb is not null) await _cache.SetAsync(fromDb);
            return fromDb;
        }
                public Task InvalidateCacheAsync(int id) => _cache.RemoveAsync(id);
    }
}
