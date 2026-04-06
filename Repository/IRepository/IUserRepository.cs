using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;

namespace ApiEcommerce.Repository.IRepository
{
    public interface IUserRepository
    {
        ICollection<ApplicationUser> GetUsers();
        ApplicationUser? GetUser(string Id);
        bool IsUniqueUser(string username);
        Task<UserLoginResponseDTO> Login(UserLoginDTO userLogin);
        Task<UserDataDTO> Register(CreateUserDTO createUserDTO);
    }
}