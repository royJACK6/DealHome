using DealHome.BLL.Models;
using DealHome.BLL.Services;

namespace DealHome.BLL.Interfaces
{
    public interface IProductService : IService<ProductModel>
    {
        void AddProduct(ProductModel model);
    }
}
