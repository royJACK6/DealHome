using AutoMapper;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Interfaces;
using DealHome.DAL.Entities;

namespace DealHome.BLL.Services
{
    public class SaleService : Service<Sale, SaleModel>, ISaleService
    {
        private IMapper _mapper;
        private ISaleRepository _repository;
        private IUserRepository _userRepository;
        private IProductRepository _productRepository;
        public SaleService(IMapper mapper, ISaleRepository repository, IUserRepository userRepository, IProductRepository productRepository) : base(mapper, repository) { 
            _mapper = mapper;
            _repository = repository;
            _userRepository = userRepository;
            _productRepository = productRepository;
        }

        public void Buy(SaleModel sale)
        {
            var user = _userRepository.GetById(sale.UserId);
            if (user == null) 
            {
                throw new ArgumentNullException("User does not exist!");
            }
            var product = _productRepository.GetById(sale.ProductId);
            if (product == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            if(product.Availability <= 0)
            {
                throw new ArgumentException("Product is not available!");
            }
            product.Availability = product.Availability - 1;

            if (user.Bill < product.Price)
            {
                throw new ArgumentException("You do not have enough funds!");
            }
            user.Bill = user.Bill - product.Price;

            var newEntity = _mapper.Map<Sale>(sale);
            _repository.Add(newEntity);
            _repository.SaveChanges();
        }
    }

}
