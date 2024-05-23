using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.ValueObjects;
using Senswave.Users.Infrastructure;

namespace Senswave.Api.Seed;

public class UsersSeed(UserContext dbContext, 
    UserManager<User> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    ILogger<UsersSeed> logger) 
    : IDatabaseSeed
{
    public int Order => 0;

    public static string[] SeededUserEmail => ["admin@gmail.com", "user@gmail.com"];

    public async Task Seed()
    {
        await AddRolesAsync();
        await AddUsersAsync();
        await dbContext.SaveChangesAsync();
    }

    private async Task AddUsersAsync()
    {
        await AddUser(SeededUserEmail[0], "Admin123!", RoleTypes.Admin);
        await AddUser(SeededUserEmail[1], "User123!", RoleTypes.User);

        logger.LogInformation("Finished seeding users.");
    }

    private async Task AddUser(string email, string password, RoleTypes role)
    {
        var userExists = await userManager.Users.AnyAsync(x => x.UserName == email);

        if (userExists)
        {
            logger.LogInformation("User {user} already exists.", email);
            return;
        }

        var user = new User
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(user, password);

        logger.LogInformation("User {user} created.", email);

        await userManager.AddToRoleAsync(user, role.NormalizedName);

        logger.LogInformation("User {user} added to role {role}.", email, role.Name);
    }

    private async Task AddRolesAsync()
    {
        await AddRole(RoleTypes.Admin);
        await AddRole(RoleTypes.User);

        logger.LogInformation("Finished seeding roles.");
    }

    private async Task AddRole(RoleTypes roleData)
    {
        var roleExists = await roleManager.RoleExistsAsync(roleData.NormalizedName);

        if (roleExists)
        {
            logger.LogInformation("Role {role} already exists.", roleData.Name);
            return;
        }

        await dbContext.Roles.AddAsync(new IdentityRole<Guid>
        {
            Name = roleData.Name,
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            Id = Guid.NewGuid(),
            NormalizedName = roleData.NormalizedName,
        });

        await dbContext.SaveChangesAsync();
    }
}
