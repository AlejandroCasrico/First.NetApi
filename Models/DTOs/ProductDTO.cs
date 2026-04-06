using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiEcommerce.Models.DTOs
{
    public class ProductDTO
    {
       
        public int ProductId { get; set; }
 
        public string? Name { get; set; }
        public string? Descripcion { get; set; }
      
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
         public string? ImageUrlLocal { get; set; }
        public string? SKU { get; set; }
        public int Stock { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime? UpdateDate { get; set; }

        //Relacion con category
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        
    }
}