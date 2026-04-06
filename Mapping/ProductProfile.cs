using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;
using AutoMapper;

namespace ApiEcommerce.Mapping
{
    public class ProductProfile: Profile
    {
        public ProductProfile()
        {
        CreateMap<Product, ProductDTO>()
        .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src=>src.Category.Nombre))
        .ReverseMap();
         CreateMap<Product, CreateProductDTO>().ReverseMap();

        CreateMap<Product, UpdateProductDTO>().ReverseMap();
        }

    }
}