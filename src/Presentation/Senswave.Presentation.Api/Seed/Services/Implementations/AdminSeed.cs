using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Senswave.Api.Seed.Configuration;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed.Services.Implementations;

public class AdminSeed(IOptions<SeedConfiguration> configuration,
    IConnectionClientService connectionService,
    UserManager<User> userManager, 
    DataSourceContext dataSourceContext, 
    HomeContext homeContext,
    DevicesContext deviceContext, 
    ILogger<UserSeed> logger) 
    : UserSeed(configuration, connectionService, userManager, dataSourceContext, homeContext, deviceContext, logger), IDatabaseSeed
{
    protected new readonly SeedConfiguration seedConfiguration = configuration.Value;
    protected new readonly SeedUserConfiguration seedUser = configuration.Value.Admin;

    public new async Task Seed()
    {
        if (!seedConfiguration.Enabled)
        {
            _logger.LogInformation("Seeding is disabled. Skipping admin initialization...");
            return;
        }

        var existingUser = await _userManager.FindByEmailAsync(seedUser.Email);

        if (existingUser is not null)
        {
            _logger.LogInformation("User {user} already seeded.", existingUser.Email);
            await StartBroker(existingUser.Id);
            return;
        }

        _logger.LogInformation("Starting seeding admin: {user}.", seedUser.Email);

        var user = await CreateUser(seedUser);
        await CreateBroker(user.Id);

        await StartBroker(user.Id);
    }
}
