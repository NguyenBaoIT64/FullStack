using Microsoft.AspNetCore.Mvc;
using OrderService.Clients;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    private readonly IInventoryClient _inventoryClient;

    public OrdersController(OrderDbContext db, IInventoryClient inventoryClient)
    {
        _db = db;
        _inventoryClient = inventoryClient;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        // check stock for each item via HTTP call (sync)
        foreach (var it in dto.Items)
        {
            var inv = await _inventoryClient.GetInventoryAsync(it.ProductId);
            if (inv is null) return BadRequest($"Product {it.ProductId} not found in inventory.");
            if (inv.Quantity < it.Quantity) return BadRequest($"Insufficient stock for product {it.ProductId}.");
        }

        // proceed to create order...
        var order = new Order { UserId = dto.UserId, Status = "pending", CreatedAt = DateTime.UtcNow };
        foreach (var it in dto.Items)
        {
            order.Items.Add(new OrderItem { ProductId = it.ProductId, Quantity = it.Quantity, UnitPrice = it.UnitPrice });
            order.Total += it.UnitPrice * it.Quantity;
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // publish order.created (existing rabbit client)
        // _rabbit.Publish("order.created", new OrderCreatedEvent(order.Id, order.UserId, order.Total, order.CreatedAt));

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id) =>
        await _db.Orders.FindAsync(id) is Order o ? Ok(o) : NotFound();
}
