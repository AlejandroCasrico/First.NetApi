using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ApiEcommerce.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/v{version:apiVersion}/[controller]")]// http:Localhost:8888/test
    [ApiController]
   [ApiVersionNeutral] // puede usarse para cualquier version

    public class ProductsController : ControllerBase
    {
        
        public readonly IProductRepository _pr;
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;
        public ProductsController(IProductRepository pr,ICategoryRepository categoryRepository, IMapper mapper)
        {
            _pr = pr;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        [AllowAnonymous]
        [HttpGet] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PaginationDataResponse<ProductDTO>>> GetProducts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize =10)
        {
            pageNumber = pageNumber < 1 ? 1: pageNumber;
            pageSize = pageSize > 100? 100 : pageSize;
            var products = await _pr.GetProductsAsync(pageNumber, pageSize);
            var totalRecords = await _pr.GetTotalCountAsync();
            var productsDto = products.Select(product => new ProductDTO
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                Name = product.Name,
                CategoryName = product.Category.Nombre
            })
            .ToList();
            var response = new PaginationDataResponse<ProductDTO>(
                productsDto, 
                pageNumber, 
                pageSize, 
                totalRecords
            );
            return Ok(response);
        }
        [AllowAnonymous]
         [HttpGet("{productId:int}", Name ="GetProduct")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult GetProduct(int productId)
        {
            var product = _pr.GetProduct(productId);
            if(product is null)
            {
                return NotFound($"EL producto con el id {productId} no existe");
            }
            var productDTO = _mapper.Map<ProductDTO>(product);
            return Ok(productDTO);
        }
        [HttpPost] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public IActionResult CreateProduct([FromForm] CreateProductDTO createProductDTO)
        {
            if(createProductDTO == null)
            {
                return BadRequest(ModelState);
            }
            if (_pr.ProductExists(createProductDTO.Name!))
            {
                ModelState.AddModelError("CustomError","El producto ya existe");
                 return BadRequest(ModelState);
            }
              if (!_categoryRepository.CategoryExists(createProductDTO.CategoryId!))
            {
                ModelState.AddModelError("CustomError",$"La categoria con el id {createProductDTO.CategoryId} no existe");
                 return BadRequest(ModelState);
            }
            var product = _mapper.Map<Product>(createProductDTO);
            //agregando imagen
            if(createProductDTO.Image != null)
            {
                NewMethod(createProductDTO,product);
            }
            else
            {
                product.ImageUrl = "https://placehold.co/600x400";
            }
            if (!_pr.CreateProduct(product))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al guardar el registro {product.Name}");
                return StatusCode(500,ModelState);
            }
            var createdProduct = _pr.GetProduct(product.ProductId);
            var productoDto = _mapper.Map<ProductDTO>(createdProduct);
            return CreatedAtRoute("GetProduct",new { productId = product.ProductId}, productoDto);
        }
        [HttpGet("searchProductByCategory/{categoryId:int}", Name ="GetProductsForCategory")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult GetProductForCategory(int  categoryId)
        {
            var products = _pr.GetProductsForCategory(categoryId);
            if(products.Count == 0)
            {
                return NotFound($"Los productos con la categoria  {categoryId} no existe");
            }
            var productsDTO = _mapper.Map<List<ProductDTO>>(products);
            return Ok(productsDTO);
        }
        [HttpGet("searchProductByNameOrDescription/{searchTerm}", Name ="searchProducts")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult SearchProducts(string  searchTerm)
        {
            var products = _pr.SearchProducts(searchTerm);
            if(products.Count == 0)
            {
                return NotFound($"Los productos con el nombre o descripcion '{searchTerm}' no existe");
            }
            var productsDTO = _mapper.Map<List<ProductDTO>>(products);
            return Ok(productsDTO);
        }
         [HttpPatch("buyProduct/{name}/{quentity:int}", Name ="buyProduct")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult BuyProduct(string  name, int quentity)
        {
          //  var products = _pr.BuyProduct(name, quentity);
           if(string.IsNullOrWhiteSpace(name) || quentity<= 0)
            {
                return BadRequest("El nombre del producto o la cantidad no son validos");
            }
            var foundProduct = _pr.ProductExists(name);
            if (!foundProduct)
            {
                return NotFound($"El producto con el nombre {name} no existe");
            }
            if(!_pr.BuyProduct(name, quentity))
            {
                ModelState.AddModelError("CustomError",$"No se pudo comprar el producto {name} o la cantidad solicitada es mayor al stock disponible");
                return BadRequest(ModelState);
            }
            var unit = quentity == 1 ? "unidad" : "unidades";
            return Ok($"Se compro la {quentity} {unit} del producto '{name}'");
        }
        [HttpPut("{productId:int}",Name ="UpdateProduct")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public IActionResult UpdateProduct(int productId,[FromForm] UpdateProductDTO updateProductDTO)
        {
            if(updateProductDTO == null)
            {
                return BadRequest(ModelState);
            }
            if (!_pr.ProductExists(productId))
            {
                ModelState.AddModelError("CustomError","El producto no  existe");
                 return BadRequest(ModelState);
            }
              if (!_categoryRepository.CategoryExists(updateProductDTO.CategoryId!))
            {
                ModelState.AddModelError("CustomError",$"La categoria con el id {updateProductDTO.CategoryId} no existe");
                 return BadRequest(ModelState);
            }
            var product = _mapper.Map<Product>(updateProductDTO);
            product.ProductId = productId;
             //agregando imagen
            if(updateProductDTO.Image != null)
            {
                NewMethod(updateProductDTO, product);
            }
            else
            {
                product.ImageUrl = "https://placehold.co/600x400";
            }
            if (!_pr.UpdateProduct(product))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al actualizar el registro {product.Name}");
                return StatusCode(500,ModelState);
            }
            return NoContent();
        }

        private void NewMethod(dynamic productDTO, Product product)
        {
            string filename = product.ProductId + Guid.NewGuid().ToString() + Path.GetExtension(productDTO.Image.FileName);
            var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProductsImages");
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }
            var filePath = Path.Combine(imagesFolder, filename);
            FileInfo file = new FileInfo(filePath);
            if (file.Exists)
            {
                file.Delete();
            }
            using var fileStream = new FileStream(filePath, FileMode.Create);
            productDTO.Image.CopyTo(fileStream);
            var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value} {HttpContext.Request.PathBase.Value}";
            product.ImageUrl = $"{baseUrl}/ProductsImages/{filename}";
            product.ImgUrlLocal = filePath;
        }

        [HttpDelete("{productId}",Name = "DeleteProduct")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
         [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
         [ProducesResponseType(StatusCodes.Status204NoContent)] 
        public IActionResult DeleteProduct(int productId)
        {
            if(productId == 0)
            {
                return BadRequest(ModelState);
            }

            var product = _pr.GetProduct(productId);
            if(product == null){
                return NotFound($"El producto con el id {productId} no existe");
            }
            if (! _pr.DeleteProduct(product))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al borrat el registro {product.Name}");
                return StatusCode(500,ModelState);
            }
    
            return NoContent();
        }
    }
}