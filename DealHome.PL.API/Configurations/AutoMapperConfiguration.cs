
using AutoMapper;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;

namespace DealHome.PL.API.Configuration
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            CreateMap<User, UserModel>().ReverseMap();
            CreateMap<Product, ProductModel>().ReverseMap();
            CreateMap<Sale, SaleModel>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<Picture, PictureModel>().ReverseMap();
        }

    }
}
