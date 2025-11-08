using ECommerceG03.Core.Abstractions;
using ECommerceG03.Core.Domain;
using ECommerceG03.Persistence.Repositories;
using System.Threading.Tasks;

namespace ECommerceG03.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _ctx;
        private GenericRepository<Product>? _products;
        private GenericRepository<ProductType>? _productTypes;

        public UnitOfWork(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public IGenericRepository<Product> Products => _products ??= new GenericRepository<Product>(_ctx);
        public IGenericRepository<ProductType> ProductTypes => _productTypes ??= new GenericRepository<ProductType>(_ctx);

        public async Task<int> CommitAsync() => await _ctx.SaveChangesAsync();
    }
}
