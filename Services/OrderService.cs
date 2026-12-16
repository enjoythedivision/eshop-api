using EshopAPI.Data;
using EshopAPI.DTOs;
using EshopAPI.Mappers;
using EshopAPI.Models;
using EshopAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EshopAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly AppDbContext _context;

    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, AppDbContext context)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _context = context;
    }

    public async Task<List<Order>> GetOrdersAsync(string userId, bool isAdmin)
    {
        return await _orderRepository.GetOrdersAsync(userId, isAdmin);
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string userId, bool isAdmin)
    {
        return await _orderRepository.GetOrderByIdAsync(id, userId, isAdmin);
    }

    public async Task<(Order? Order, string? Error, bool ProductNotFound)> CreateOrderAsync(
        CreateOrderDto orderDto, string? userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var order = orderDto.ToEntity(userId);

        foreach (var orderItem in orderDto.Items)
        {
            var product = await _productRepository.GetProductByIdAsync(orderItem.ProductId);

            if (product is null)
            {
                return (
                    Order: null,
                    Error: $"Product with ID {orderItem.ProductId} not found.",
                    ProductNotFound: true);
            }

            var stockUpdated = await _productRepository.DecreaseStockAsync(
                orderItem.ProductId, orderItem.Quantity);

            if (!stockUpdated)
            {
                return (
                    Order: null,
                    Error: $"Not enough stock for {product.Title}.",
                    ProductNotFound: false);
            }

            order.OrderItems.Add(product.ToOrderItem(orderItem.Quantity));
        }

        order.TotalAmount = order.OrderItems.Sum(item => item.Subtotal);

        await _orderRepository.CreateOrderAsync(order);

        await transaction.CommitAsync();

        return (Order: order, Error: null, ProductNotFound: false);
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
       return await _orderRepository.DeleteOrderAsync(id);
    }
}
