using EshopAPI.DTOs;
using EshopAPI.Models;
using EshopAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EshopAPI.Mappers;

namespace EshopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products.Select(p => p.ToResponseDto()).ToList());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product is null) return NotFound("Product not found.");
            return Ok(product.ToResponseDto());
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(Product.Category category)
        {
            var products = await _productService.GetProductsByCategoryAsync(category);
            return Ok(products.Select(p => p.ToResponseDto()).ToList());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto productDto)
        {
            var product = await _productService.CreateProductAsync(productDto);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product.ToResponseDto());
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto productDto)
        {
            var product = await _productService.UpdateProductAsync(id, productDto);
            if (product is null) return NotFound("Product not found.");
            return Ok(product.ToResponseDto());
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProductAsync(id);
            if (deleted) return NoContent();
            else return NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/restock")]
        public async Task<IActionResult> RestockProduct(
            int id, [FromQuery] int quantity)
        {
            if (quantity <= 0) return BadRequest("Quantity must be greater than zero.");
            return await _productService.RestockProductAsync(id, quantity) ? NoContent() : NotFound("Product not found.");
        }
    }
}
