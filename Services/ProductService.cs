
using EshopAPI.Data;
using EshopAPI.DTOs;
using EshopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EshopAPI.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(Product.Category category)
    {
        return await _context.Products.Where(p => p.ProductCategory == category).ToListAsync();
    }

    public async Task<Product> CreateProductAsync(CreateProductDto productDto)
    {
        var product = new Product
        {
            Title = productDto.Title,
            Artist = productDto.Artist,
            Description = productDto.Description,
            Price = productDto.Price,
            Stock = productDto.Stock,
            ImageUrl = productDto.ImageUrl,
            ProductCategory = productDto.ProductCategory
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var productToDelete = await _context.Products.FindAsync(id);

        if (productToDelete is null) return false;

        _context.Products.Remove(productToDelete);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RestockProductAsync(int id, int quantity)
    {
        if (quantity <= 0) return false;

        var updatedRows = await _context.Products.Where(p => p.Id == id)
            .ExecuteUpdateAsync(update => update.SetProperty(
                p => p.Stock,
                p => p.Stock + quantity));

        return updatedRows > 0;
    }

    public async Task<Product?> UpdateProductAsync(int id, UpdateProductDto productDto)
    {
        var productToEdit = await _context.Products.FindAsync(id);

        if (productToEdit is null) return null;

        productToEdit.Title = productDto.Title;
        productToEdit.ImageUrl = productDto.ImageUrl;
        productToEdit.Artist = productDto.Artist;
        productToEdit.Description = productDto.Description;
        productToEdit.Price = productDto.Price;
        productToEdit.ProductCategory = productDto.ProductCategory;

        await _context.SaveChangesAsync();

        return productToEdit;
    }
}