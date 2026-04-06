using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class UserLoginDTO
    {
        [Required(ErrorMessage = "El campo user es requerido")]
         public string? Username { get; set; }
        [Required(ErrorMessage = "El campo password es requerido")]
        public string? Password { get; set; }
    
    }
}