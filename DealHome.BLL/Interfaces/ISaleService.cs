using DealHome.BLL.Models;
using DealHome.BLL.Services;

namespace DealHome.BLL.Interfaces
{
    public interface ISaleService : IService<SaleModel>
    {
        void Buy(SaleModel sale);
    }
}
