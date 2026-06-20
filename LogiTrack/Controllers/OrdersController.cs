using LogiTrack.Core.Constants;
using LogiTrack.Core.Interfaces;
using LogiTrack.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _orderService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return order is null ? NotFound(new { message = $"Order {id} not found." }) : Ok(order);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.ManagerOnly)]
    public async Task<IActionResult> Create([FromBody] Order order)
    {
        var created = await _orderService.CreateAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = created.OrderId }, created);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PolicyNames.ManagerOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _orderService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = $"Order {id} not found." });
    }
}
