using AutoMapper;
using eCommerce.ProductService.BusinessLogicLayer.DTO;
using eCommerce.ProductService.DataAccessLayer.Entities;

namespace eCommerce.ProductService.BusinessLogicLayer.Mappers
{
    public class ProductUpdateRequestToPtoductMappingProfile : Profile
    {
        public ProductUpdateRequestToPtoductMappingProfile()
        {
            CreateMap<ProductUpdateRequest, Product>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
                .ForMember(dest => dest.ProductID, opt => opt.MapFrom(src=>src.ProductID));
        }
    }
}
