using AutoMapper;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;
using DealHome.DAL.Repositories;

namespace DealHome.BLL.Services
{
    public class UserService : Service<User, UserModel>, IUserService
    {
        private IMapper _mapper;
        private IUserRepository _repository;
        public UserService(IMapper mapper, IUserRepository repository) : base(mapper, repository)
        {
            _mapper = mapper;
            _repository = repository;
        }
        public void UpdateBill(UserModel userModel)
        {
            var existingUser = _repository.GetById(userModel.Id);
            existingUser.Bill = userModel.Bill;
            _repository.SaveChanges();
        }
    }
}
    