using AutoMapper;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;

namespace DealHome.PL.MVC.Configurations
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            CreateMap<User, UserModel>().ReverseMap();
            CreateMap<Product, ProductModel>().ReverseMap();
            CreateMap<Sale, SaleModel>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();
        }

    }
}
