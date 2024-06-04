using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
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

        var devices = await devicesContext.Devices
            .Where(x => x.OwnerId == user.Id)
            .ToListAsync();

        if (devices.Count > 0)
        {
            logger.LogInformation("Devices for user {user} already exist", user.Email);
            return;
        }

        var home = await context.Homes
            .Include(x => x.Rooms)
            .Where(x => x.Name == "My Home")
            .FirstOrDefaultAsync(x => x.OwnerId == user.Id);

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
            Topic = $"plantMonitor/air/dht11/1/temperature",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var subscribtion1 = new Subscribtion
        {
            Broker = broker,
            Topic = $"plantMonitor/air/dht11/1/temperature/unit",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await dsContext.Subscribtions.AddRangeAsync([subscribtion, subscribtion1]);
        await dsContext.SaveChangesAsync();

        var device = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "Lamp",
                Icon = "bulb-outline",
            },
            RoomReferenceId = home.Rooms.First().Id,
            StateOperation = null,
        };

        var device1 = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "Heater",
                Icon = "flame-outline",
            },

            RoomReferenceId = home.Rooms.Last().Id,
            StateOperation = null,
        };

        var device2 = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "TV",
                Icon = "tv-outline",
            },
            StateOperation = null,
        };

        var device3 = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "Lamp Kitchen",
                Icon = "bulb-outline",
            },
            StateOperation = null,
        };

        var device4 = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "LEDS My Room",
                Icon = "bulb-outline",
            },
            StateOperation = null,
        };

        var device5 = new Device
        {
            OwnerId = user.Id,
            HomeReferenceId = home.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Dashboards = [],
            View = new DeviceView
            {
                Name = "TV 2",
                Icon = "tv-outline",
            },
            StateOperation = null,
        };

        await devicesContext.Devices.AddRangeAsync([device, device1, device2, device3, device4, device5]);
        await devicesContext.SaveChangesAsync();

        var operation = new Operation
        {
            Device = device,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            DataSourceReferenceId = subscribtion.Id,
            Name = "Seeded Operation",
            IsJsonMatch = false,
            OperationType = OperationType.TextValue,
            OperationConfiguration = "{}",
        };

        var operation0 = new Operation
        {
            Device = device,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            DataSourceReferenceId = subscribtion1.Id,
            Name = "Seeded Operation",
            IsJsonMatch = true,
            OperationType = OperationType.TextValue,
            OperationConfiguration = "{\"jsonFieldName\": [\"unit\"]}",
        };

        var operation1 = new Operation
        {
            Device = device1,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            DataSourceReferenceId = subscribtion.Id,
            Name = "Seeded Operation",
            IsJsonMatch = true,
            OperationType = OperationType.BooleanValue,
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"],\"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
        };

        var operation2 = new Operation
        {
            Device = device1,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,

            DataSourceReferenceId = subscribtion.Id,
            Name = "Seeded Operation",
            IsJsonMatch = true,
            OperationType = OperationType.NumberValue,
            OperationConfiguration = "{\"jsonFieldName\": [\"value\", \"value\"], \"numericType\": true, \"numericTypeCheck\": true , \"minNumericValue\": \"0\", \"maxNumericValue\": \"100\"}",
        };

        await devicesContext.Operations.AddRangeAsync([operation, operation0, operation1, operation2]);
        await devicesContext.SaveChangesAsync();

        var dashboard = new Dashboard
        {
            OwnerId = user.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Device = device,
            Bar = new DashboardBar
            {
                Icon = "eye-outline",
                Name = "Data",
            },
            Widgets = [],
            Layout = new DashboardLayout
            {
                Columns = 4,
                Rows = 10,
            },
        };

        var dashboard1 = new Dashboard
        {
            OwnerId = user.Id,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            Device = device,
            Bar = new DashboardBar
            {
                Icon = "hardware-chip-outline",
                Name = "Hardware",
            },
            Widgets = [],
            Layout = new DashboardLayout
            {
                Columns = 4,
                Rows = 10,
            },
        };

        await devicesContext.Dashboards.AddRangeAsync([dashboard, dashboard1]);
        await devicesContext.SaveChangesAsync();

        var widgets = new List<Widget>
        {
            new()
            {
                Dashboard = dashboard,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
                Operation = operation1,
                WidgetEnabled = true,
                Layout = new WidgetLayout
                {
                    Icon = "american-football-outline",
                    Name = "Farenheit",
                },
                Position = new WidgetPosition
                {
                    Height = 1,
                    Width = 2,
                    X = 0,
                    Y = 0,
                },
                Type = WidgetType.Button,
                WidgetConfiguration = "{\"buttonPayload\": \"F\"}",
            },
            new()
            {
                Dashboard = dashboard,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
                Operation = operation1,
                WidgetEnabled = true,
                Layout = new WidgetLayout
                {
                    Icon = "american-football-outline",
                    Name = "Farenheit",
                },
                Position = new WidgetPosition
                {
                    Height = 1,
                    Width = 2,
                    X = 0,
                    Y = 0,
                },
                Type = WidgetType.RadioButton,
                WidgetConfiguration = "{\"options\": [{\"optionName\":\"Farenheit\",\"icon\":\"thermometer-outline\",\"value\":\"F\"}, {\"optionName\":\"Celcius\",\"icon\":\"thermometer-outline\",\"value\":\"C\"}, {\"optionName\":\"Kelwin\",\"icon\":\"thermometer-outline\",\"value\":\"K\"}]}",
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
                    Icon = "baseball-outline",
                    Name = "Not working",
                },
                Position = new WidgetPosition
                {
                    Height = 1,
                    Width = 2,
                    X = 0,
                    Y = 0,
                },
                Type = WidgetType.ValueDisplay,
                WidgetConfiguration = "{\"DefaultDisplay\": \"No Value\"}",
            },
        };

        await devicesContext.Widgets.AddRangeAsync(widgets);
        await devicesContext.SaveChangesAsync();
    }
}
