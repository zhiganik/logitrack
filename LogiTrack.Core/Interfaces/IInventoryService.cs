using LogiTrack.Core.Models;

namespace LogiTrack.Core.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventoryItem>> GetAllAsync();
    Task<InventoryItem> CreateAsync(InventoryItem item);
    Task<bool> DeleteAsync(int id);
}
