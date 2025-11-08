using System.Threading.Tasks;
using ECommerceG03.Core.Domain;

namespace ECommerceG03.Core.Abstractions
{
    public interface IUnitOfWork
    {
        IGenericRepository<Product> Products { get; }
        IGenericRepository<ProductType> ProductTypes { get; }
        Task<int> CommitAsync();
    }
}
