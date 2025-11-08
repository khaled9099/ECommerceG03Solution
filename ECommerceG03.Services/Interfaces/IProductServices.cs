using ECommerceG03.Services.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerceG03.Services.Interfaces
{
    public interface IProductServices
    {
        Task<IEnumerable<TypeDto>> GetAllTypes();
        Task<ProductDto?> GetProductById(int id);
    }
}
