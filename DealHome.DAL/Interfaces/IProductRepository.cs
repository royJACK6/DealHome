using DealHome.DAL.Entities;

namespace DealHome.DAL.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Product GetByName(string name);
    }
}
