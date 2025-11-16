using Microsoft.AspNetCore.Mvc;
using Store.Omar.Services;
using Store.Omar.Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {



        [HttpGet] //baseUrl/api/Products
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _serviceManager.ProductService.GetAllProductsAsync();
            if (result is null)
                return BadRequest();
            return Ok(result);
        }

        [HttpGet("{id}")]  //baseUrl/api/Products/{id}
        public async Task<IActionResult> GetProductByIdAsync(int? id)
        {
            if(id is null) return BadRequest();
            var result = await _serviceManager.ProductService.GetProductByIdAsync(id.Value);
            if (result is null)
                return NotFound();
            return Ok(result);
        }
        [HttpGet("brands")] //baseUrl/api/Products/brands
        public async Task<IActionResult> GetAllBrands()
        {
            var result = await _serviceManager.ProductService.GetAllBrandsAsync();
            if (result is null)
                return BadRequest();
            return Ok(result);
        }

        [HttpGet("types")] //baseUrl/api/Products/types
        public async Task<IActionResult> GetAllTypes()
        {
            var result = await _serviceManager.ProductService.GetAllTypesAsync();
            if (result is null)
                return BadRequest();
            return Ok(result);
        }

    }
}
