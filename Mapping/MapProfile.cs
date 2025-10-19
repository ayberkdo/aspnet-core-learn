using AutoMapper;
using aspnet_test321.Models;
using aspnet_test321.ViewModels;

namespace aspnet_test321.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Product, ProductModel>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();
        }
    }
}
