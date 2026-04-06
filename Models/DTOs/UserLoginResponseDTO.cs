using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class UserLoginResponseDTO
    {
        public UserDataDTO? User { get; set; }
        public string? Token { get; set; }
        public string? Message { get; set; }
    }
}