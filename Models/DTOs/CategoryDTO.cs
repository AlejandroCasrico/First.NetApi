using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class CategoryDTO
    {
 
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public DateTime CreationDate { get; set; }
    }
}