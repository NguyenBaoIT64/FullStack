using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly ProductDbContext _db;

    public ProductsController(ProductDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Products.Include(p => p.Category).ToListAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await _db.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product model)
    {
        model.Id = Guid.NewGuid();
        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Product model)
    {
        var exists = await _db.Products.FindAsync(id);
        if (exists is null) return NotFound();
        exists.Code = model.Code;
        exists.Name = model.Name;
        exists.CostPrice = model.CostPrice;
        exists.SalePrice = model.SalePrice;
        exists.ImageUrl = model.ImageUrl;
        exists.CategoryId = model.CategoryId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var exists = await _db.Products.FindAsync(id);
        if (exists is null) return NotFound();
        _db.Products.Remove(exists);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
