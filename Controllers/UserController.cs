using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models.DTOs;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersionNeutral]
    public class UserController:ControllerBase
    {
        private readonly IUserRepository _ur;
        public UserController(IUserRepository ur)
        {
            _ur = ur;
        }
        [HttpGet] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            var users = _ur.GetUsers();
            var usersDto = users.Select(user => new UserDTO
            {
                Id= user.Id,
                UserName = user.UserName,
                Name = user.Name
            })
            .ToList();
            return Ok(usersDto);
        }
         [HttpGet("{userId}", Name ="GetUser")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult GetUser(string userId)
        {
            var user = _ur.GetUser(userId);
            if(user is null)
            {
                return NotFound($"EL usuario con el id {userId} no existe");
            }
            var userDTO =  new UserDTO
            {
                Id= user.Id,
                UserName = user.UserName,
                Name = user.Name
            };
            return Ok(userDTO);
        }
        [AllowAnonymous]
        [HttpPost(Name ="RegisterUser")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public async Task<IActionResult> RegisterUser([FromBody] CreateUserDTO createUserDTO)
        {
             if(createUserDTO == null || !ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
            if (string.IsNullOrWhiteSpace(createUserDTO.Username))
            {
                return BadRequest("Username es requerido");
            }
            if (!_ur.IsUniqueUser(createUserDTO.Username))
            {
                return BadRequest("El usuario ya existe");
            }
            var result =  await _ur.Register(createUserDTO);
            if(result == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,"Error al registrar el usuario");
            }
            return CreatedAtRoute("GetUser",new {userId = result.Id}, result);
        }
        [AllowAnonymous]
        [HttpPost("Login",Name ="LoginUser")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
          public async Task<IActionResult> LoginUser([FromBody] UserLoginDTO userLoginDTO)
        {
             if(userLoginDTO == null || !ModelState.IsValid)
            {
               return BadRequest(ModelState); 
            }
           
            var  user =  await _ur.Login(userLoginDTO);
            if(user == null)
            {
                return Unauthorized();
            }
           return  Ok(user);
        }
    }
}