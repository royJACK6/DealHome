using AutoMapper;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;
using DealHome.DAL.Interfaces;

namespace DealHome.BLL.Services
{
    public class ProductService : Service<Product, ProductModel>, IProductService
    {
        private IMapper _mapper;
        private IProductRepository _repository;
        private ICategoryRepository _categoryRepository;
        public ProductService(IMapper mapper, IProductRepository repository, ICategoryRepository categoryRepository) : base(mapper, repository)
        {
            _mapper = mapper;
            _repository = repository;
            _categoryRepository = categoryRepository;
        }
        public void AddProduct(ProductModel product)
        {
            var category = _categoryRepository.GetById(product.CategoryId);
            if (category == null)
            {
                throw new ArgumentNullException("Category does not exist!");
            }
            var newEntity = _mapper.Map<Product>(product);
            _repository.Add(newEntity);
            _repository.SaveChanges();
        }
    }

}
