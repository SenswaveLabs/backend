using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain;

public class UserContext(DbContextOptions<UserContext> dbContextOptions) : IdentityDbContext<User>(dbContextOptions)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
