using EshopAPI.DTOs;
using EshopAPI.Mappers;
using EshopAPI.Models;
using EshopAPI.Repositories;

namespace EshopAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _repository.GetProductsAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _repository.GetProductByIdAsync(id);
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(Product.Category category)
    {
        return await _repository.GetProductsByCategoryAsync(category);
    }

    public async Task<Product> CreateProductAsync(CreateProductDto productDto)
    {
        var product = productDto.ToEntity();
        await _repository.CreateProductAsync(product);
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _repository.DeleteProductAsync(id);
    }

    public async Task<bool> RestockProductAsync(int id, int quantity)
    {
        if (quantity <= 0) return false;
        return await _repository.RestockProductAsync(id, quantity);
    }

    public async Task<Product?> UpdateProductAsync(
    int id, UpdateProductDto productDto)
    {
        var product = await _repository.GetProductByIdAsync(id);

        if (product is null) return null;

        product.UpdateEntity(productDto);

        await _repository.SaveChangesAsync();

        return product;
    }
}