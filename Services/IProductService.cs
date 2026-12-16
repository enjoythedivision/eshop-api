using EshopAPI.DTOs;
using EshopAPI.Models;


namespace EshopAPI.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(CreateProductDto productDto);
    Task<List<Product>> GetProductsByCategoryAsync(Product.Category category);
    Task<Product?> UpdateProductAsync(int id, UpdateProductDto productDto);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> RestockProductAsync(int id, int quantity);

}
