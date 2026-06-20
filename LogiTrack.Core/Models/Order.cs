using System.Globalization;

namespace LogiTrack.Core.Models;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime DatePlaced { get; set; }
    public List<InventoryItem> Items { get; set; } = new();

    public void AddItem(InventoryItem item) => Items.Add(item);

    public void RemoveItem(int itemId)
    {
        var item = Items.FirstOrDefault(i => i.ItemId == itemId);
        if (item is not null) Items.Remove(item);
    }

    public string GetOrderSummary() =>
        $"Order #{OrderId} for {CustomerName} | Items: {Items.Count} | Placed: {DatePlaced.ToString("M/d/yyyy", CultureInfo.InvariantCulture)}";
}
