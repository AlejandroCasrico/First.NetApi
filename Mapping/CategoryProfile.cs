using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models.DTOs;
using AutoMapper;

namespace ApiEcommerce.Mapping
{
    public class CategoryProfile : Profile
    {
     public CategoryProfile()
     {
        CreateMap<Category,CategoryDTO>().ReverseMap();
        CreateMap<Category,CreateCategoryDTO>().ReverseMap();
     }   
    }
}