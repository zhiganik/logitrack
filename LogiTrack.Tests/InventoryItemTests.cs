using LogiTrack.Core.Models;

namespace LogiTrack.Tests;

[TestFixture]
public class InventoryItemTests
{
    [Test]
    public void DisplayInfo_WritesCorrectFormatToConsole()
    {
        var item = new InventoryItem { ItemId = 1, Name = "Pallet Jack", Quantity = 12, Location = "Warehouse A" };
        var writer = new StringWriter();
        Console.SetOut(writer);

        item.DisplayInfo();

        Assert.That(writer.ToString().Trim(), Is.EqualTo("Item: Pallet Jack | Quantity: 12 | Location: Warehouse A"));
    }

    [TearDown]
    public void RestoreConsole() => Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
}
