using LogiTrack.Core.Constants;
using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Interfaces.Repositories;
using LogiTrack.Core.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace LogiTrack.Core.Services;

public class InventoryService : IInventoryService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    private readonly IInventoryRepository      _repository;
    private readonly IMemoryCache              _cache;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(IInventoryRepository repository, IMemoryCache cache, ILogger<InventoryService> logger)
    {
        _repository = repository;
        _cache      = cache;
        _logger     = logger;
    }

    public async Task<IEnumerable<InventoryItem>> GetAllAsync()
    {
        if (_cache.TryGetValue(CacheKeys.InventoryAll, out List<InventoryItem>? cached))
        {
            _logger.LogInformation("{CacheKey} served from cache", CacheKeys.InventoryAll);
            return cached!;
        }

        var items = await _repository.GetAllAsync();
        _cache.Set(CacheKeys.InventoryAll, items, CacheDuration);
        return items;
    }

    public async Task<InventoryItem> CreateAsync(InventoryItem item)
    {
        var created = await _repository.AddAsync(item);
        _cache.Remove(CacheKeys.InventoryAll);
        return created;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (deleted) _cache.Remove(CacheKeys.InventoryAll);
        return deleted;
    }
}
