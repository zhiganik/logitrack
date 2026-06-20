using LogiTrack.Core.Models;

namespace LogiTrack.Tests;

[TestFixture]
public class OrderTests
{
    private Order _order = null!;
    private InventoryItem _item1 = null!;
    private InventoryItem _item2 = null!;

    [SetUp]
    public void SetUp()
    {
        _order = new Order { OrderId = 1001, CustomerName = "Samir", DatePlaced = new DateTime(2025, 4, 5) };
        _item1 = new InventoryItem { ItemId = 1, Name = "Pallet Jack", Quantity = 5, Location = "Warehouse A" };
        _item2 = new InventoryItem { ItemId = 2, Name = "Forklift",    Quantity = 2, Location = "Warehouse B" };
    }

    [Test]
    public void AddItem_IncreasesItemCount()
    {
        _order.AddItem(_item1);
        _order.AddItem(_item2);

        Assert.That(_order.Items.Count, Is.EqualTo(2));
    }

    [Test]
    public void RemoveItem_ByItemId_DecreasesItemCount()
    {
        _order.AddItem(_item1);
        _order.AddItem(_item2);

        _order.RemoveItem(_item1.ItemId);

        Assert.That(_order.Items.Count, Is.EqualTo(1));
        Assert.That(_order.Items, Does.Not.Contain(_item1));
    }

    [Test]
    public void RemoveItem_NonExistentId_DoesNothing()
    {
        _order.AddItem(_item1);

        _order.RemoveItem(999);

        Assert.That(_order.Items.Count, Is.EqualTo(1));
    }

    [Test]
    public void GetOrderSummary_ReturnsCorrectFormat()
    {
        _order.AddItem(_item1);
        _order.AddItem(_item2);

        Assert.That(_order.GetOrderSummary(), Is.EqualTo("Order #1001 for Samir | Items: 2 | Placed: 4/5/2025"));
    }

    [Test]
    public void GetOrderSummary_WithNoItems_ShowsZeroCount()
    {
        Assert.That(_order.GetOrderSummary(), Is.EqualTo("Order #1001 for Samir | Items: 0 | Placed: 4/5/2025"));
    }
}
