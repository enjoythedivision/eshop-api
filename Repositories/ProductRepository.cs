using EshopAPI.Data;
using EshopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EshopAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Product>> GetProductsAsync()
    {
        return await _context.Products.AsNoTracking().ToListAsync();

    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var productToRemove = await _context.Products.FindAsync(id);
        if (productToRemove is null) return false;
        _context.Products.Remove(productToRemove);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(Product.Category category)
    {
        return await _context.Products.Where(p => p.ProductCategory == category).AsNoTracking().ToListAsync();
    }

    public async Task<bool> RestockProductAsync(int id, int quantity)
    {
        var updatedRows = await _context.Products.Where(p => p.Id == id)
            .ExecuteUpdateAsync(update => update.SetProperty(
                p => p.Stock,
                p => p.Stock + quantity));

        return updatedRows > 0;
    }


    public async Task<bool> DecreaseStockAsync(int id, int quantity)
    {
        var updatedRows = await _context.Products.Where(p => p.Id == id && p.Stock >= quantity)
            .ExecuteUpdateAsync(update => update.SetProperty(
                p => p.Stock,
                p => p.Stock - quantity));

        return updatedRows > 0;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
