using AutoMapper;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Interfaces;
using DealHome.DAL.Entities;

namespace DealHome.BLL.Services
{
    public class CategoryService : Service<Category, CategoryModel>, ICategoryService
    {
        private IMapper _mapper;
        private ICategoryRepository _repository;
        public CategoryService(IMapper mapper, ICategoryRepository repository) : base(mapper, repository)
        {
            _mapper = mapper;
            _repository = repository;
        }
    }
}
