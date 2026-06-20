using LogiTrack.Core.Models;

namespace LogiTrack.Core.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<Order> CreateAsync(Order order);
    Task<bool> DeleteAsync(int id);
}
