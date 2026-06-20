using LogiTrack.Core.Constants;
using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Interfaces.Repositories;
using LogiTrack.Core.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace LogiTrack.Core.Services;

public class OrderService : IOrderService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    private readonly IOrderRepository      _repository;
    private readonly IMemoryCache          _cache;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IOrderRepository repository, IMemoryCache cache, ILogger<OrderService> logger)
    {
        _repository = repository;
        _cache      = cache;
        _logger     = logger;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        if (_cache.TryGetValue(CacheKeys.OrdersAll, out List<Order>? cached))
        {
            _logger.LogInformation("{CacheKey} served from cache", CacheKeys.OrdersAll);
            return cached!;
        }

        var orders = await _repository.GetAllAsync();
        _cache.Set(CacheKeys.OrdersAll, orders, CacheDuration);
        return orders;
    }

    public Task<Order?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<Order> CreateAsync(Order order)
    {
        order.DatePlaced = DateTime.UtcNow;
        var created = await _repository.AddAsync(order);
        _cache.Remove(CacheKeys.OrdersAll);
        return created;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (deleted) _cache.Remove(CacheKeys.OrdersAll);
        return deleted;
    }
}
