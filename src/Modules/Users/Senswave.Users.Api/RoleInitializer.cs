using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Persistence;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.ValueObjects;

namespace Senswave.Users.Domain;

public class RoleInitializer(UserContext dbContext, 
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<RoleInitializer> logger) 
    : IInitializer
{
    public async Task Initialize()
    {
        await AddRolesAsync();
        await dbContext.SaveChangesAsync();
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
