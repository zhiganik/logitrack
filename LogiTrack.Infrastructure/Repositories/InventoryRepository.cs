using LogiTrack.Core.Interfaces.Repositories;
using LogiTrack.Core.Models;
using LogiTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Infrastructure.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly LogiTrackContext _context;

    public InventoryRepository(LogiTrackContext context) => _context = context;

    public async Task<IEnumerable<InventoryItem>> GetAllAsync() =>
        await _context.InventoryItems.AsNoTracking().ToListAsync();

    public async Task<InventoryItem> AddAsync(InventoryItem item)
    {
        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);
        if (item is null) return false;

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
