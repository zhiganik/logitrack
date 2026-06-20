using LogiTrack.Core.Models;

namespace LogiTrack.Core.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?>             GetByIdAsync(int id);
    Task<Order>              AddAsync(Order order);
    Task<bool>               DeleteAsync(int id);
}
