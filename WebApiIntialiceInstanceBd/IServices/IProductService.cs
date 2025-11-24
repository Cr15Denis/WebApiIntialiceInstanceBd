using WebApiIntialiceInstanceBd.Models;

namespace WebApiIntialiceInstanceBd.IServices
{
    public interface IProductService
    {
        Task<List<Product>> ReadProductsAsync();
    }
}
