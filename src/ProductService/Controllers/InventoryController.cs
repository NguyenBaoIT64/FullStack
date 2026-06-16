using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;
using ProductService.Events;
using SharedEvents.Events;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventoryController : ControllerBase
{
    private readonly ProductDbContext _db;
    private readonly RabbitMqPublisher _publisher;

    public InventoryController(ProductDbContext db, RabbitMqPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    [HttpGet("{productId:guid}")]
    public async Task<IActionResult> Get(Guid productId)
    {
        var item = await _db.Inventory.FindAsync(productId);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("receive")]
    public async Task<IActionResult> ReceiveStock([FromBody] ReceiveStockDto dto)
    {
        var item = await _db.Inventory.FindAsync(dto.ProductId);
        if (item is null)
        {
            item = new InventoryItem { ProductId = dto.ProductId, Quantity = dto.Quantity, Threshold = dto.Threshold };
            _db.Inventory.Add(item);
        }
        else
        {
            item.Quantity += dto.Quantity;
            item.Threshold = dto.Threshold;
        }

        await _db.SaveChangesAsync();

        var evt = new StockUpdatedEvent(dto.ProductId, item.Quantity, item.Threshold, DateTime.UtcNow);
        _publisher.Publish("stock.updated", evt);

        return Ok(item);
    }

    [HttpPost("adjust")]
    public async Task<IActionResult> Adjust([FromBody] AdjustStockDto dto)
    {
        var item = await _db.Inventory.FindAsync(dto.ProductId);
        if (item is null) return NotFound();
        item.Quantity = dto.NewQuantity;
        await _db.SaveChangesAsync();

        var evt = new StockUpdatedEvent(dto.ProductId, item.Quantity, item.Threshold, DateTime.UtcNow);
        _publisher.Publish("stock.updated", evt);

        return Ok(item);
    }
}

public sealed class ReceiveStockDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public int Threshold { get; set; } = 5;
}

public sealed class AdjustStockDto
{
    public Guid ProductId { get; set; }
    public int NewQuantity { get; set; }
}
