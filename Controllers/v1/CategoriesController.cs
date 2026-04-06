using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Constants;
using ApiEcommerce.Models.DTOs;
using ApiEcommerce.Repository;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ApiEcommerce.Controllers.v1
{
    [Route("api/v{version:apiVersion}/[controller]")]// http:Localhost:8888/test
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize(Roles ="Admin")]
   // [EnableCors("AllowSpecificOrigin")]
    public class CategoriesController: ControllerBase
    {
        private readonly ICategoryRepository _ct;
        private readonly IMapper _mapper;
        public CategoriesController(ICategoryRepository ct, IMapper mapper)
        {
            _ct = ct;
            _mapper = mapper;
        }
        [AllowAnonymous]
        [HttpGet] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Obsolete("Este metodo esta obsoleto Use GetCategoriesById de la v2")]
      //  [MapToApiVersion("1.0")]
      //  [EnableCors("AllowSpecificOrigin")]
        public IActionResult GetCategories()
        {
            var categories = _ct.GetCategories();
        
            var categoriesDTO = categories.
            Select(category => new CategoryDTO
            {
                Id = category.Id,
                Nombre = category.Nombre
            })
            .ToList();

            return Ok(categoriesDTO);
        }
      
        [AllowAnonymous]
        [HttpGet("{id:int}", Name ="GetCategory")] 
     //   [ResponseCache(Duration = 60)]
        [ResponseCache(CacheProfileName = CacheProfiles.Default10)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
         public IActionResult GetCategory(int id)
        {
            var category = _ct.GetCategory(id);
            if(category is null)
            {
                return NotFound($"La categoria con el id {id} no existe");
            }
            var categoryDTO = new CategoryDTO
            {
                Id = category.Id,
                Nombre = category.Nombre
            };
            return Ok(categoryDTO);
        }
        [HttpPost] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public IActionResult CreateCategory([FromBody] CreateCategoryDTO createCategoryDTO)
        {
            if(createCategoryDTO == null)
            {
                return BadRequest(ModelState);
            }
            if (_ct.CategoryExists(createCategoryDTO.Nombre!))
            {
                ModelState.AddModelError("CustomError","La categoria ya existe");
                 return BadRequest(ModelState);
            }
            var category = new Category
            {
                Nombre = createCategoryDTO.Nombre
            };
            if (!_ct.CreateCategory(category))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al guardar el registro {category.Nombre}");
                return StatusCode(500,ModelState);
            }
            return CreatedAtRoute("GetCategory",new { id = category.Id}, category);
        }
        [HttpPatch("{id:int}", Name ="UpdateCategory")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public IActionResult UpdateCategory(int id,[FromBody] CreateCategoryDTO updateCategoryDTO)
        {
            if (!_ct.CategoryExists(id))
            {
                return NotFound($"La categoria con el id {id} no existe");
            }
            if(updateCategoryDTO == null)
            {
                return BadRequest(ModelState);
            }
           if (_ct.CategoryExists(updateCategoryDTO.Nombre!))
            {
                ModelState.AddModelError("CustomError","La categoria ya existe");
                 return BadRequest(ModelState);
            }
            var category = _ct.GetCategory(id);
            category!.Nombre = updateCategoryDTO.Nombre;
            if (!_ct.UpdateCategory(category))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al actualizar el registro {category.Nombre}");
                return StatusCode(500,ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{id:int}", Name ="DeleteCategory")] 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
         public IActionResult DeleteCategory(int id)
        {
            if (!_ct.CategoryExists(id))
            {
                return NotFound($"La categoria con el id {id} no existe");
            }
           var category = _ct.GetCategory(id);
             if (category == null)
            {
                return NotFound($"La categoria con el id {id} no existe");
            }
            if (!_ct.DeleteCategory(category))
            {
                ModelState.AddModelError("CustomError",$"Algo salio mal al eliminar el registro {category.Nombre}");
                return StatusCode(500,ModelState);
            }
            return NoContent();
        }
    }
}