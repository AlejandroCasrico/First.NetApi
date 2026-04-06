using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class CreateUserDTO
    {
        [Required(ErrorMessage = "El campo username es requerido")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "El campo name es requerido")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "El campo password es requerido")]
        public string? Password { get; set; }
        [Required(ErrorMessage = "El campo role es requerido")]
        public string? Role { get; set; }
    }
}