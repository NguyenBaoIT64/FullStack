using System.ComponentModel.DataAnnotations;

namespace OrderService.Models;

public sealed class OrderItem
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
