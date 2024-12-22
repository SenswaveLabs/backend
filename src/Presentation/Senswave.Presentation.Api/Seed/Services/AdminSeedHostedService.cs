using MassTransit;
using Microsoft.Extensions.Options;
using Senswave.Api.Seed.Configuration;

namespace Senswave.Api.Seed.Services;

public class AdminSeedHostedService(
        IOptions<SeedConfiguration> configuration,
        IBusControl busControl,
        IServiceScopeFactory scopeFactory,
        ILogger<UserSeedHostedService> logger)
    : UserSeedHostedService(configuration, busControl, scopeFactory, logger)
{
    protected new readonly SeedConfiguration seedConfiguration = configuration.Value;
    protected new readonly SeedUserConfiguration seedUser = configuration.Value.Admin;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!seedConfiguration.Enabled)
        {
            _logger.LogInformation("Seeding is disabled. Skipping admin initialization...");
            return;
        }

        await WaitForBus();

        var existingUser = await _userManager.FindByEmailAsync(seedUser.Email);

        if (existingUser is not null)
        {
            _logger.LogInformation("User {user} already seeded.", existingUser.Email);
            await StartBroker(existingUser.Id, seedUser);
            return;
        }

        _logger.LogInformation("Starting seeding admin: {user}.", seedUser.Email);

        var user = await CreateUser(seedUser);
        await CreateBroker(user.Id);

        await StartBroker(user.Id, seedUser);
    }
}
