using EshopAPI.DTOs;
using EshopAPI.Models;

namespace EshopAPI.Mappers;

public static class ProductMapper
{
    public static ProductResponseDto ToResponseDto(this Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Title = product.Title,
            Artist = product.Artist,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            ProductCategory = product.ProductCategory,
        };
    }

    public static void UpdateEntity(this Product product, UpdateProductDto dto)
    {
        product.Title = dto.Title;
        product.ImageUrl = dto.ImageUrl;
        product.Artist = dto.Artist;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.ProductCategory = dto.ProductCategory;
    }
}
