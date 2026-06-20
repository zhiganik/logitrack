using LogiTrack.Core.Models;

namespace LogiTrack.Core.Interfaces.Repositories;

public interface IInventoryRepository
{
    Task<IEnumerable<InventoryItem>> GetAllAsync();
    Task<InventoryItem>              AddAsync(InventoryItem item);
    Task<bool>                       DeleteAsync(int id);
}
