using System;
using AutoMapper;
using Talabat.Core.Entity;
using Talabat.Dtos;

namespace Talabat.Helpers
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {

            CreateMap<Product, ProductToReturnDto>()
                .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(dest => dest.ProductCategory, opt => opt.MapFrom(src => src.ProductCategory.Name))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<ProductPictureUrlResolver>());
        }

    }
}
