using System.ComponentModel.DataAnnotations;

namespace UserService.Models;

public sealed class AppUser
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "Sales";
}
