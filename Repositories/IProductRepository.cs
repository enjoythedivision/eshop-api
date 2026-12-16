using System;
using EshopAPI.Models;

namespace EshopAPI.Repositories;

public interface IProductRepository
{
    public Task<List<Product>> GetProductsAsync();
    public Task<Product?> GetProductByIdAsync(int id);
    public Task<List<Product>> GetProductsByCategoryAsync(Product.Category category);
    public Task CreateProductAsync(Product product);
    public Task<bool> DeleteProductAsync(int id);
    public Task<bool> RestockProductAsync(int id, int quantity);
    Task<bool> DecreaseStockAsync(int id, int quantity);
    public Task SaveChangesAsync();
}