using System.ComponentModel.DataAnnotations;

namespace ProductService.Models;

public sealed class Product
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Code { get; set; } = null!;

    [Required]
    public string Name { get; set; } = null!;

    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public string? ImageUrl { get; set; }

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
}
