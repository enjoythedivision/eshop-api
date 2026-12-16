using EshopAPI.Models;

namespace EshopAPI.Repositories;

public interface IOrderRepository
{
    public Task<List<Order>> GetOrdersAsync(string userId, bool isAdmin);
    public Task<Order?> GetOrderByIdAsync(int id, string userId, bool isAdmin);
    public Task CreateOrderAsync(Order order);
    public Task<bool> DeleteOrderAsync(int id);
}