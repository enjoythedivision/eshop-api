using EshopAPI.DTOs;
using EshopAPI.Models;

namespace EshopAPI.Services;

public interface IOrderService
{
    Task<List<Order>> GetOrdersAsync(string userId, bool isAdmin);
    Task<Order?> GetOrderByIdAsync(int id, string userId, bool isAdmin);
    Task<(Order? Order, string? Error, bool ProductNotFound)> CreateOrderAsync(CreateOrderDto orderDto, string? userId);
    Task<bool> DeleteOrderAsync(int id);

}
