using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data;

public sealed class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
}
