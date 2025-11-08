using ECommerceG03.Services.Interfaces;

namespace ECommerceG03.Services
{
    public interface IServicesManager
    {
        IProductServices ProductServices { get; }
    }

    public class ServicesManager : IServicesManager
    {
        public IProductServices ProductServices { get; }

        public ServicesManager(IProductServices productServices)
        {
            ProductServices = productServices;
        }
    }
}
