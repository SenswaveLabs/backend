using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Persistence;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.ValueObjects;

namespace Senswave.Users.Domain;

public class UserDatabaseInitializer(UserContext dbContext, 
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<UserDatabaseInitializer> logger) 
    : IDatabaseInitializer
{
    public async Task Initialize()
    {
        await AddRolesAsync();
        await AddUsersAsync();
        await dbContext.SaveChangesAsync();
    }

    private async Task AddUsersAsync()
    {
        await AddUser("admin@gmail.com", "Admin123!", RoleTypes.Admin);
        await AddUser("user@gmail.com", "User123!", RoleTypes.User);

        logger.LogInformation("Initialized users.");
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

        logger.LogInformation("Initialized roles.");
    }

    private async Task AddRole(RoleTypes roleData)
    {
        var roleExists = await roleManager.FindByNameAsync(roleData.NormalizedName);

        if (roleExists is not null)
        {
            logger.LogInformation("Role {role} already exists.", roleData.Name);
            return;
        }

        await dbContext.Roles.AddAsync(new IdentityRole
        {
            Name = roleData.Name,
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            Id = Guid.NewGuid().ToString(),
            NormalizedName = roleData.NormalizedName,
        });

        await dbContext.SaveChangesAsync();
    }
}
