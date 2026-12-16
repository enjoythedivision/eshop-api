using EshopAPI.DTOs;
using EshopAPI.Models;

namespace EshopAPI.Mappers;

public static class OrderMapper
{
    public static OrderResponseDto ToResponseDto(this Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Email = order.Email,
            ShippingAddress = order.ShippingAddress,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Items = order.OrderItems.Select(item => new OrderItemResponseDto
            {
                ProductTitle = item.ProductTitle,
                ProductArtist = item.ProductArtist,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }

    public static Order ToEntity(this CreateOrderDto dto, string? userId)
    {
        return new Order
        {
            CustomerName = dto.CustomerName,
            Email = dto.Email,
            ShippingAddress = dto.ShippingAddress,
            UserId = userId
        };
    }

    public static OrderItem ToOrderItem(this Product product, int quantity)
    {
        return new OrderItem
        {
            ProductTitle = product.Title,
            ProductArtist = product.Artist,
            Quantity = quantity,
            UnitPrice = product.Price
        };
    }
}
