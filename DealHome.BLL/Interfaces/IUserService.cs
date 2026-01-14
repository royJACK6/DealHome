using DealHome.BLL.Models;
using DealHome.BLL.Services;
using System.Security.Cryptography;

namespace DealHome.BLL.Interfaces
{
    public interface IUserService : IService<UserModel>
    {
        void UpdateBill(UserModel model);
    }
}
