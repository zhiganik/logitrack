using LogiTrack.Core.Models;
using LogiTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LogiTrack.Tests;

[TestFixture]
public class DatabaseTests
{
    private LogiTrackContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<LogiTrackContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new LogiTrackContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [Test]
    public void CanSeedAndQueryInventoryItems()
    {
        _context.InventoryItems.Add(new InventoryItem { Name = "Pallet Jack", Quantity = 12, Location = "Warehouse A" });
        _context.SaveChanges();

        var items = _context.InventoryItems.ToList();

        Assert.That(items.Count,       Is.EqualTo(1));
        Assert.That(items[0].Name,     Is.EqualTo("Pallet Jack"));
        Assert.That(items[0].Quantity, Is.EqualTo(12));
        Assert.That(items[0].Location, Is.EqualTo("Warehouse A"));
    }

    [Test]
    public void CanSeedOrderWithItems_AndQueryThem()
    {
        var order = new Order
        {
            CustomerName = "Samir",
            DatePlaced   = new DateTime(2025, 4, 5),
            Items        = new List<InventoryItem>
            {
                new InventoryItem { Name = "Pallet Jack", Quantity = 12, Location = "Warehouse A" },
                new InventoryItem { Name = "Forklift",    Quantity = 3,  Location = "Warehouse B" }
            }
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        var saved = _context.Orders.Include(o => o.Items).First();

        Assert.That(saved.CustomerName, Is.EqualTo("Samir"));
        Assert.That(saved.Items.Count,  Is.EqualTo(2));
    }

    [Test]
    public void GetOrderSummary_AfterPersist_ReturnsCorrectString()
    {
        var order = new Order
        {
            CustomerName = "Samir",
            DatePlaced   = new DateTime(2025, 4, 5),
            Items        = new List<InventoryItem>
            {
                new InventoryItem { Name = "Pallet Jack", Quantity = 12, Location = "Warehouse A" },
                new InventoryItem { Name = "Forklift",    Quantity = 3,  Location = "Warehouse B" }
            }
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        var saved = _context.Orders.Include(o => o.Items).First();

        Assert.That(saved.GetOrderSummary(),
            Is.EqualTo($"Order #{saved.OrderId} for Samir | Items: 2 | Placed: 4/5/2025"));
    }
}
