using EshopAPI.Data;
using EshopAPI.DTOs;
using EshopAPI.Models;
using EshopAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EshopAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly AppDbContext _context;

    public OrderService(IOrderRepository repository, IProductRepository productRepository, AppDbContext context)
    {
        _repository = repository;
        _productRepository = productRepository;
        _context = context;
    }

    public async Task<List<Order>> GetOrdersAsync(string userId, bool isAdmin)
    {
        return await _repository.GetOrdersAsync(userId, isAdmin);
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string userId, bool isAdmin)
    {
        return await _repository.GetOrderByIdAsync(id, userId, isAdmin);
    }

    public async Task<(Order? Order, string? Error, bool ProductNotFound)> CreateOrderAsync(
        CreateOrderDto orderDto, string? userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var order = new Order
        {
            CustomerName = orderDto.CustomerName,
            Email = orderDto.Email,
            ShippingAddress = orderDto.ShippingAddress,
            UserId = userId,
        };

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

            order.OrderItems.Add(new OrderItem
            {
                ProductTitle = product.Title,
                ProductArtist = product.Artist,
                Quantity = orderItem.Quantity,
                UnitPrice = product.Price
            });
        }

        order.TotalAmount = order.OrderItems.Sum(item => item.Quantity * item.UnitPrice);

        await _repository.CreateOrderAsync(order);

        await transaction.CommitAsync();

        return (Order: order, Error: null, ProductNotFound: false);
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
       return await _repository.DeleteOrderAsync(id);
    }
}
