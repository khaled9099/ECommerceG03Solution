using ECommerceG03.Core.Abstractions;
using ECommerceG03.Services.Dtos;
using ECommerceG03.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceG03.Services.Implementations
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork _uow;

        public ProductServices(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypes()
        {
            var types = await _uow.ProductTypes.GetAllAsync();
            return types.Select(t => new TypeDto { Id = t.Id, Name = t.Name });
        }

        public async Task<ProductDto?> GetProductById(int id)
        {
            var p = await _uow.Products.GetByIdAsync(id);
            if (p == null) return null;
            var type = await _uow.ProductTypes.GetByIdAsync(p.TypeId);
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                TypeName = type?.Name
            };
        }
    }
}
