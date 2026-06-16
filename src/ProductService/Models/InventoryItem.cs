using System.ComponentModel.DataAnnotations;

namespace ProductService.Models;

public sealed class InventoryItem
{
    [Key]
    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    public int Threshold { get; set; } = 5;
}
