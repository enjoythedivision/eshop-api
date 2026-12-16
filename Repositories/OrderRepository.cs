using EshopAPI.Data;
using EshopAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EshopAPI.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateOrderAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var orderToDelete = await _context.Orders.FindAsync(id);
        if (orderToDelete is null) return false;
        _context.Orders.Remove(orderToDelete);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Order?> GetOrderByIdAsync(int id, string userId, bool isAdmin)
    {
        return await _context.Orders.AsNoTracking().Where(o => o.UserId == userId || isAdmin).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Order>> GetOrdersAsync(string userId, bool isAdmin)
    {
        return await _context.Orders.AsNoTracking().Where(o => o.UserId == userId || isAdmin).Include(o => o.OrderItems).ToListAsync();
    }
}
