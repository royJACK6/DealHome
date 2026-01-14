using AutoMapper;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.BLL.Services
{
    public class LoginService : Service<Login, LoginModel>, ILoginService
    {
        private IMapper _mapper;
        private ILoginRepository _repository;

        public LoginService(IMapper mapper, ILoginRepository repository) : base(mapper, repository)
        {
            _mapper = mapper;
            _repository = repository;
        }
    }
}
