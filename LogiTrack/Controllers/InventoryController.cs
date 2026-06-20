using LogiTrack.Core.Constants;
using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService) => _inventoryService = inventoryService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _inventoryService.GetAllAsync());

    [HttpPost]
    [Authorize(Policy = PolicyNames.ManagerOnly)]
    public async Task<IActionResult> Create([FromBody] InventoryItem item)
    {
        var created = await _inventoryService.CreateAsync(item);
        return CreatedAtAction(nameof(GetAll), new { id = created.ItemId }, created);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PolicyNames.ManagerOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _inventoryService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = $"Inventory item {id} not found." });
    }
}
