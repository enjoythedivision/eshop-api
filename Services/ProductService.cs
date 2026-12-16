using EshopAPI.DTOs;
using EshopAPI.Mappers;
using EshopAPI.Models;
using EshopAPI.Repositories;

namespace EshopAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _productRepository.GetProductsAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _productRepository.GetProductByIdAsync(id);
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(Product.Category category)
    {
        return await _productRepository.GetProductsByCategoryAsync(category);
    }

    public async Task<Product> CreateProductAsync(CreateProductDto productDto)
    {
        var product = productDto.ToEntity();
        await _productRepository.CreateProductAsync(product);
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _productRepository.DeleteProductAsync(id);
    }

    public async Task<bool> RestockProductAsync(int id, int quantity)
    {
        if (quantity <= 0) return false;
        return await _productRepository.IncreaseStockAsync(id, quantity);
    }

    public async Task<Product?> UpdateProductAsync(
    int id, UpdateProductDto productDto)
    {
        var product = await _productRepository.GetProductByIdAsync(id);

        if (product is null) return null;

        product.UpdateEntity(productDto);

        await _productRepository.SaveChangesAsync();

        return product;
    }
}