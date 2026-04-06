using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models.DTOs;

namespace ApiEcommerce.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Descripcion { get; set; }
        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        [Required]
        public string? SKU { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime? UpdateDate { get; set; }
        public string? ImgUrlLocal { get; set; }
        //Relacion con category
        public int CategoryId { get; set; }
         [ForeignKey("CategoryId")]
         public required Category Category { get; set; }
    }
}