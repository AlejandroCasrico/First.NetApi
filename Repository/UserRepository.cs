using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;
using ApiEcommerce.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ApiEcommerce.Repository
{
    public class UserRepository : IUserRepository
    {
        public readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        private string? secretkey;
        public UserRepository(ApplicationDbContext db, IConfiguration configuration, 
        UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _db = db;
            secretkey =configuration.GetValue<string>("ApiSettings:SecretKey");
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }
        public ApplicationUser? GetUser(String Id)
        {
            return _db.ApplicationUsers.FirstOrDefault(u => u.Id == Id);
        }

        public ICollection<ApplicationUser> GetUsers()
        {
           return _db.ApplicationUsers.OrderBy(u => u.UserName).ToList();
        }

        public bool IsUniqueUser(string username)
        {
            return !_db.Users.Any(u => u.UserName.ToLower().Trim() == username.ToLower().Trim());
        }

        public async Task<UserLoginResponseDTO> Login(UserLoginDTO userLogin)
        {
            if (string.IsNullOrEmpty(userLogin.Username))
            {
                return new UserLoginResponseDTO()
                {
                    Token ="",
                    User = null,
                    Message ="El username es requerido"
                };
            }
            var user = await _db.ApplicationUsers.FirstOrDefaultAsync<ApplicationUser>(u => u.UserName != null && u.UserName.ToLower().Trim() == userLogin.Username.ToLower().Trim() );
            if(user == null)
            {
                 return new UserLoginResponseDTO()
                {
                    Token ="",
                    User = null,
                    Message ="Username no encontrado"
                };
            }
             if (userLogin.Password == null)
            {
                return new UserLoginResponseDTO()
                {
                    Token ="",
                    User = null,
                    Message ="El password es requerido"
                };
            }
            bool isValid = await _userManager.CheckPasswordAsync(user,userLogin.Password);
            if (!isValid)
            {
                 return new UserLoginResponseDTO()
                {
                    Token ="",
                    User = null,
                    Message ="Las credenciales son incorrectas"
                };
            }
            //JWT
            var HandlerToken = new JwtSecurityTokenHandler();
            if (string.IsNullOrWhiteSpace(secretkey))
            {
                throw new InvalidOperationException("Secret key no configurada");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var key = Encoding.UTF8.GetBytes(secretkey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id",user.Id.ToString()),
                    new Claim("username",user.UserName ?? string.Empty),
                    new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? string.Empty),
                }
                ),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = HandlerToken.CreateToken(tokenDescriptor);
            return new UserLoginResponseDTO()
            {
                Token = HandlerToken.WriteToken(token),
                User = new UserDataDTO
                {
                    Id = user.Id,
                    Username = user.UserName,
                    Name = user.Name
                },
                Message = "Usuario Loggeado correctamente"
            };
        }

        public async Task<UserDataDTO> Register(CreateUserDTO createUserDTO)
        {
           if (string.IsNullOrEmpty(createUserDTO.Username))
            {
              throw new ArgumentNullException("El username es requerido");
            }
            
            if (createUserDTO.Password == null)
            {
               throw new ArgumentNullException("El password es requerido");
            }
            var user = new ApplicationUser()
            {
                UserName = createUserDTO.Username,
                Email = createUserDTO.Username,
                NormalizedEmail = createUserDTO.Username.ToUpper(),
                Name = createUserDTO.Name
            };
            var result  = await _userManager.CreateAsync(user,createUserDTO.Password);
            if (result.Succeeded)
            {
                var userRole = createUserDTO.Role ?? "User";
                var roleExists = await _roleManager.RoleExistsAsync(userRole);
                if (!roleExists)
                {
                    var identityRole = new IdentityRole(userRole);
                    await _roleManager.CreateAsync(identityRole);
                }
                await _userManager.AddToRoleAsync(user,userRole);
                var createdUser = _db.ApplicationUsers.FirstOrDefault(u => u.UserName == createUserDTO.Username);
                return _mapper.Map<UserDataDTO>(createdUser);
            }
            var errors = string.Join(",", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"No se pudo crear el registro ,error:{errors}");
        } 
    }
}