using System.ComponentModel.DataAnnotations;

namespace ProductService.Models;

public sealed class Category
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Name { get; set; } = null!;

    public Guid? ParentCategoryId { get; set; }
}
