using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;
using AutoMapper;

namespace ApiEcommerce.Mapping
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
                CreateMap<User,UserDTO>().ReverseMap();      
                 CreateMap<User,UserLoginDTO>().ReverseMap(); 
                 CreateMap<User,CreateUserDTO>().ReverseMap(); 
                 CreateMap<User,UserLoginResponseDTO>().ReverseMap();      
                CreateMap<ApplicationUser,UserDataDTO>().ReverseMap();  
                  CreateMap<ApplicationUser,UserDTO>().ReverseMap();  
        }
       
    }
}