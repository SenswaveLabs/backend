

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.ValueObjects;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Domain;
using Senswave.Users.Domain.Entity;

namespace Senswave.Api.Seed;

public class DevicesSeed(HomeContext context, DataSourceContext dsContext, DevicesContext devicesContext, UserManager<User> userManager, ILogger<DevicesSeed> logger) : IDatabaseSeed
{
    public int Order => 5;

    public async Task Seed()
    {
        await SeedModuleForUser("admin@gmail.com");
        await SeedModuleForUser("user@gmail.com");
    }

    private async Task SeedModuleForUser(string v)
    {
        var user = await userManager.FindByEmailAsync(v);

        if (user == null)
        {
            logger.LogWarning("User with email {email} not found", v);
            return;
        }

        var home = await context.Homes.FirstOrDefaultAsync(x => x.OwnerId == user.Id);

        if (home == null)
        {
            logger.LogWarning("Home for user {user} not found", user.Email);
            return;
        }

        var broker = await dsContext.Brokers.
            Where(x => x.OwnerId == user.Id)
            .FirstAsync();

        if (broker == null)
        {
            logger.LogWarning("Broker for user {user} not found", user.Email);
            return;
        }

        var subscribtion = new Subscribtion
        {
            Broker = broker,
            Topic = $"Seed/Topic/{Guid.NewGuid()}",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await dsContext.Subscribtions.AddAsync(subscribtion);
        await dsContext.SaveChangesAsync();

        var operation = new Operation
        {
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            DataReferenceId = subscribtion.Id,
            IsJsonMatch = true,
            OperationType = OperationType.TextValue,
            OperationConfiguration = "{\"jsonFieldNmae\": \"value\"}",
        };

        await devicesContext.Operations.AddAsync(operation);
        await devicesContext.SaveChangesAsync();

        var device = new Device
        {
            OwnerId = Guid.Parse(user.Id),
            HomeId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            Dashboards = [],
            View = new DeviceView
            {
                Name = "Seed Device",
                Icon = "default",
            },
            StateOperation = null,
        };

        await devicesContext.Devices.AddAsync(device);
        await devicesContext.SaveChangesAsync();

        var dashboard = new Dashboard
        {
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Device = device,
            Bar = new DashboardBar
            {
                IconReference = "default",
                Name = "Seed Dashboard",
            },
            Widgets = [],
            Layout = new DashboardLayout
            {
                Columns = 4,
                Rows = 10,
            },
        };

        await devicesContext.Dashboards.AddAsync(dashboard);
        await devicesContext.SaveChangesAsync();

        var widgets = new List<Widget>
        {
            new()
            {
                Dashboard = dashboard,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
                Operation = operation,
                WidgetEnabled = true,
                Layout = new WidgetLayout
                {
                    IconReference = "default",
                    Name = "Seed Widget",
                },
                Position = new WidgetPosition
                {
                    Height = 1,
                    Width = 2,
                    X = 0,
                    Y = 0,
                },
                Type = WidgetType.Button,
                WidgetConfiguration = "{\"buttonPayload\": \"value\"}",
            },
            new() 
            {
                Dashboard = dashboard,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
                Operation = operation,
                WidgetEnabled = true,
                Layout = new WidgetLayout
                {
                    IconReference = "default",
                    Name = "Seed Widget",
                },
                Position = new WidgetPosition
                {
                    Height = 1,
                    Width = 2,
                    X = 0,
                    Y = 0,
                },
                Type = WidgetType.Switch,
                WidgetConfiguration = "{\"switchOnPayload\": \"on\", \"switchOffPayload\": \"off\"}",
            },
        };

        await devicesContext.Widgets.AddRangeAsync(widgets);
        await devicesContext.SaveChangesAsync();
    }
}
