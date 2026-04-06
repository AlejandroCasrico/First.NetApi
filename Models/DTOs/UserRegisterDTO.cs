using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class UserRegisterDTO
    {
        public string? ID { get; set; }
        public string? Name { get; set; }
        public required string UserName { get; set; }
        public string? Role { get; set; }
        public required string? Password { get; set; }
    }
}