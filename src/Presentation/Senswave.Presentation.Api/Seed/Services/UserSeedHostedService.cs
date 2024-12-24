using System.Collections;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Api.Seed.Configuration;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.ValueObjects;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.ValueObjects;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Infrastructure;
using Senswave.Users.Domain.Entity;
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Automations.Infrastructure;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Senswave.Api.Seed.Services;

public class UserSeedHostedService : BackgroundService, IDisposable
{
    protected readonly SeedConfiguration seedConfiguration;
    protected readonly SeedUserConfiguration seedUser;

    protected readonly ILogger<UserSeedHostedService> _logger;
    protected readonly IBusControl _busControl;
    protected readonly IServiceScope _scope;

    protected readonly IClientService _clientService;
    protected readonly DataSourcesContext _dataSourceContext;
    protected readonly HomesContext _homeContext;
    protected readonly DevicesContext _deviceContext;
    protected readonly AutomationsContext _automationsContext;
    protected readonly UserManager<User> _userManager;

    public UserSeedHostedService(
        IOptions<SeedConfiguration> configuration,
        IBusControl busControl,
        IServiceScopeFactory scopeFactory,
        ILogger<UserSeedHostedService> logger)
    {
        seedConfiguration = configuration.Value;
        seedUser = configuration.Value.User;

        _logger = logger;
        _busControl = busControl;

        _scope = scopeFactory.CreateScope();

        _clientService = _scope.ServiceProvider.GetRequiredService<IClientService>();
        _dataSourceContext = _scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        _homeContext = _scope.ServiceProvider.GetRequiredService<HomesContext>();
        _deviceContext = _scope.ServiceProvider.GetRequiredService<DevicesContext>();
        _automationsContext = _scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        _userManager = _scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!seedConfiguration.Enabled)
        {
            _logger.LogInformation("Seeding is disabled. Skipping user initialization...");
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

        _logger.LogInformation("Starting seeding user: {user}.", seedUser.Email);

        var user = await CreateUser(seedUser);
        var broker = await CreateBroker(user.Id);

        var home = await CreateHome(user.Id, broker.Id);
        var livingRoom = await CreateRoom(home, "Living Room");
        var kitchen = await CreateRoom(home, "Kitchen");
        var testsRoom = await CreateRoom(home, "Tests Room");

        var ed1 = await CreateDevice(user.Id, home.Id, "Empty Device 1", livingRoom.Id);
        await CreateDashboard(ed1);

        await CreateDevice(user.Id, home.Id, "Empty Device 2", kitchen.Id);

        var picoLamp = await CreatePicoLamp(broker, user.Id, home.Id, testsRoom.Id);
        await CreatePlantMonitor(broker, user.Id, home.Id, testsRoom.Id);
        var picoController = await CreatePicoController(broker, user.Id, home.Id);
        var moveDetector = await CreateMoveDetector(broker, user.Id, home.Id, testsRoom.Id);

        await CreateTurnOnLamp(picoLamp["state"], picoController["brightness"], picoLamp["mode"], home.Id);
        await CreateTurnOnLampOnMovement(picoLamp["state"], moveDetector["movement"], picoLamp["mode"],
            picoController["brightness"], home.Id);
        await StartBroker(user.Id, seedUser);
    }

    protected async Task WaitForBus()
    {
        while (true)
        {
            var health = _busControl.CheckHealth();

            if (health.Status == BusHealthStatus.Healthy)
                return;

            await Task.Delay(100);
        }
    }

    #region Base Entities
    protected async Task StartBroker(Guid userId, SeedUserConfiguration seedUserConfiguration)
    {
        _logger.LogInformation("Starting connection for user {user}.", seedUserConfiguration.Email);

        var broker = await _dataSourceContext.Brokers
            .Include(x => x.Subscribtions)
            .FirstAsync(x => x.OwnerId == userId && x.BrokerInfo.Url == seedUserConfiguration.Broker.Url);

        var newSession = new Session
        {
            Broker = broker,
            Finished = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _dataSourceContext.Sessions.ExecuteUpdateAsync(x => x.SetProperty(s => s.Finished, true));
        await _dataSourceContext.Sessions.AddAsync(newSession);
        await _dataSourceContext.SaveChangesAsync();

        var model = new StartClientModel
        {
            BrokerId = broker.Id,
            SessionId = newSession.Id,

            Server = broker.BrokerInfo.Url,
            ClientName = broker.BrokerInfo.ClientName,
            ProtocolVersion = broker.BrokerInfo.ProtocolVersion,
            Port = broker.BrokerInfo.Port,
            UseTls = broker.BrokerInfo.UseTls,

            Subscribtions = broker.Subscribtions.Select(x => x.Topic).ToList(),

            Username = seedUserConfiguration.Broker.Username,
            Password = seedUserConfiguration.Broker.Password
        };

        var status = await _clientService.StartClient(model, CancellationToken.None);

        _logger.LogInformation("Connection started for user {user}.", seedUserConfiguration.Email);
    }

    protected async Task<Automation> CreateAutomation(Automation automation)
    {
        await _automationsContext.Automations.AddAsync(automation);
        await _automationsContext.SaveChangesAsync();
        
        _logger.LogInformation("Automation {automation} created for home {home}", automation.Name, automation.HomesReferenceId);

        return automation;
    }
    
    protected async Task<Room> CreateRoom(Home home, string name)
    {
        var room = new Room
        {
            Home = home,
            Name = name,
        };

        await _homeContext.Rooms.AddAsync(room);
        await _homeContext.SaveChangesAsync();

        _logger.LogInformation("Room {room} created for user {user}.", name, seedUser.Email);

        return room;
    }
    protected async Task<User> CreateUser(SeedUserConfiguration seedUser)
    {
        var user = new User
        {
            UserName = seedUser.Email,
            Email = seedUser.Email,
            EmailConfirmed = true,
        };

        var result = await _userManager.CreateAsync(user, seedUser.Password);

        if (!result.Succeeded)
        {
            _logger.LogError("Error creating user {user}.", seedUser.Email);
            throw new ArgumentException("Error creating user.");
        }

        await _userManager.AddToRoleAsync(user, seedUser.UserRole.NormalizedName);

        _logger.LogInformation("User created {user} with role {role}.", seedUser.Email, seedUser.Role);

        return user;
    }
    protected async Task<Broker> CreateBroker(Guid user)
    {
        var broker = new Broker
        {
            OwnerId = user,
            Name = seedUser.Broker.Name,
            Description = "Seed broker Connection",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            BrokerInfo = new BrokerInfo
            {
                Url = seedUser.Broker.Url,
                Port = seedUser.Broker.Port,
                ClientName = Guid.NewGuid().ToString(),
                ProtocolVersion = BrokerProtocolVersion.MqttV5,
                UseTls = true,
            }
        };

        await _dataSourceContext.Brokers.AddAsync(broker);

        await _dataSourceContext.SaveChangesAsync();

        _logger.LogInformation("Broker created for user {user}.", seedUser.Email);

        return broker;
    }
    protected async Task<Home> CreateHome(Guid user, Guid broker)
    {
        var home = new Home
        {
            OwnerId = user,
            DataSourceId = broker,
            Name = "Seed Home",
            Icon = "planet-outline",
            Location = new Location
            {
                Latitude = 75.1,
                Longitude = 89.2,
            },
            Description = "Seed Home Connection",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _homeContext.Homes.AddAsync(home);
        await _homeContext.SaveChangesAsync();

        _logger.LogInformation("Home created for user {user}.", seedUser.Email);

        return home;
    }
    protected async Task<Device> CreateDevice(Guid user, Guid home, string name, Guid? roomId = null)
    {
        var device = new Device
        {
            HomeOwnerId = user,
            HomeReferenceId = home,
            RoomReferenceId = roomId ?? null,
            Name = name,
            Icon = "bulb-outline",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Devices.AddAsync(device);
        await _deviceContext.SaveChangesAsync();

        _logger.LogInformation("Device: {device} created for user {user}.", name, seedUser.Email);

        return device;
    }
    protected async Task<Dashboard> CreateDashboard(Device device)
    {
        var dashboard = new Dashboard
        {
            Widgets = [],
            Device = device,
            Bar = new DashboardBar
            {
                Name = "Bar 1",
                Icon = "eye-outline",
            },
            Layout = new DashboardLayout
            {
                Columns = 5,
                Rows = 10,
            },
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Dashboards.AddAsync(dashboard);
        await _deviceContext.SaveChangesAsync();

        _logger.LogInformation("Dashboard created for user {user}.", seedUser.Email);

        return dashboard;
    }
    protected async Task<Subscribtion> CreateSubscribtion(Broker broker, string topic)
    {
        var exists = await _dataSourceContext
            .Subscribtions
            .FirstOrDefaultAsync(x => x.Topic == topic && x.Broker.Id == broker.Id);

        if (exists is not null)
            return exists;

        var subscribtion = new Subscribtion
        {
            Broker = broker,
            Topic = topic,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _dataSourceContext.Subscribtions.AddAsync(subscribtion);
        await _dataSourceContext.SaveChangesAsync();

        _logger.LogInformation("Subscribtion: {topic} created for user {user}.", topic, seedUser.Email);

        return subscribtion;
    }

    protected async Task<Operation> CreateOperationWithSubscribtion(string name, Device device, Broker broker, string topic, string configuration, OperationType operationType)
    {
        var subscribtion = await CreateSubscribtion(broker, topic);

        var dataReference = await GetOrCreateDataReference(device.Id, subscribtion.Id);

        var operation = new Operation
        {
            Name = name,
            DataReference = dataReference,
            Device = device,
            OperationType = operationType,
            OperationConfiguration = configuration,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Operations.AddAsync(operation);
        await _deviceContext.SaveChangesAsync();

        _logger.LogInformation("Operation: {operation} created for user {user}.", operation.Name, seedUser.Email);

        return operation;
    }

    private async Task<DataSourceDataReference> GetOrCreateDataReference(Guid deviceId, Guid subscribtionId)
    {
        var dataReference = await _deviceContext.DataReferences
            .FirstOrDefaultAsync(x => x.DeviceId == deviceId && x.DataSourceDataReferenceId == subscribtionId);

        if (dataReference is not null)
            return dataReference;

        dataReference = new DataSourceDataReference
        {
            DataSourceDataReferenceId = subscribtionId,
            DeviceId = deviceId,
        };

        await _deviceContext.DataReferences.AddAsync(dataReference);
        await _deviceContext.SaveChangesAsync();
        return await _deviceContext.DataReferences
            .FirstAsync(x => x.DeviceId == deviceId && x.DataSourceDataReferenceId == subscribtionId);
    }

    #endregion

    #region MoveDetector

    public async Task<IDictionary<string, Guid>> CreateMoveDetector(Broker broker, Guid user, Guid home, Guid room)
    {
        var device = await CreateDevice(user, home, "MoveDetector", room);
        var dashboard = await CreateDashboard(device);
        
        await _deviceContext.SaveChangesAsync();
        var moveOperation = await AddMoveDetector(broker, dashboard);
        
        _logger.LogInformation("Device: MoveDetector created for user {user}.", seedUser.Email);
        
        return new Dictionary<string, Guid>
        {
            {"movement", moveOperation}
        };
    }

    public async Task<Guid> AddMoveDetector(Broker broker, Dashboard dashboard)
    {
        var operation = await CreateOperationWithSubscribtion(
            "DetectMovement",
            dashboard.Device,
            broker,
            "movement",
            "{\"jsonFieldName\": [\"detected\"], \"isJson\": true}",
            OperationType.TextValue // Send "detected" when detect movement
        );

        var widget = new Widget()
        {
            Dashboard = dashboard,
            Operation = operation,
            Layout = new WidgetLayout
            {
                Name = "Movement",
                Icon = "move-outline"
            },
            Position = new WidgetPosition
            {
                X = 1,
                Y = 1,
                Height = 1,
                Width = 1
            },
            Type = WidgetType.ValueDisplay,
            WidgetConfiguration = "{\"defaultDisplay\": \"No people in room\"}",
            WidgetEnabled = true,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        
        
        await _deviceContext.Widgets.AddAsync(widget);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }
    
    #endregion
    
    #region Pico Lamp

    protected async Task<IDictionary<string,Guid>> CreatePicoLamp(Broker broker, Guid user, Guid home, Guid roomId)
    {
        var device = await CreateDevice(user, home, "Pico Lamp", roomId);
        var dashboard = await CreateDashboard(device);
        var operation = await CreateOperationWithSubscribtion("Stan Lampki", device,
            broker,
            "state",
            "{\"jsonFieldName\": [\"state\"], \"isJson\": true, \"numericTypeCheck\": true, \"minValue\": 0, \"maxValue\": 1}",
            OperationType.IntegerValue);

        _deviceContext.Devices.Update(device);
        await _deviceContext.SaveChangesAsync();

        var switchStateWidget = new Widget
        {
            Dashboard = dashboard,

            Type = WidgetType.Switch,
            Position = new WidgetPosition
            {
                X = 0,
                Y = 0,
                Width = 4,
                Height = 1,
            },
            Layout = new WidgetLayout
            {
                Icon = "american-football-outline",
                Name = "Status",
            },
            Operation = operation,
            WidgetEnabled = true,
            WidgetConfiguration = "{}",

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Widgets.AddAsync(switchStateWidget);
        await _deviceContext.SaveChangesAsync();

        var modeOperation = await AddPicoLampModes(broker, dashboard);
        var brightness = await AddPicoLampBrightnes(broker, dashboard);

        _logger.LogInformation("Device: Pico Lamp created for user {user}.", seedUser.Email);

        return new Dictionary<string, Guid>
        {
            { "state", operation.Id }, { "mode", modeOperation }, { "brightness", brightness }
        };
    }
    private async Task<Guid> AddPicoLampModes(Broker broker, Dashboard dashboard)
    {
        var operation = await CreateOperationWithSubscribtion(
            "Tryby działania",
            dashboard.Device,
            broker,
            "new_mode",
            "{\"jsonFieldName\": [\"mode\"], \"isJson\": true, \"numericTypeCheck\": true , \"minValue\": 0, \"maxValue\": 10}",
            OperationType.NumberValue);

        var radioButtonOptions = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption()
                {
                    Order = 1,
                    Icon = "bulb-outline",
                    Name = "Normal",
                    Value = "1",
                },
                new RadioButtonOption()
                {
                    Order = 2,
                    Icon = "bulb-outline",
                    Name = "Party",
                    Value = "2",
                },
                new RadioButtonOption()
                {
                    Order = 3,
                    Icon = "bulb-outline",
                    Name = "Party 2",
                    Value = "3",
                },
                new RadioButtonOption()
                {
                    Order = 4,
                    Icon = "bulb-outline",
                    Name = "Loading",
                    Value = "4",
                },
                new RadioButtonOption()
                {
                    Order = 5,
                    Icon = "bulb-outline",
                    Name = "RGB",
                    Value = "5",
                },
            ]
        };

        var switchStateWidget = new Widget
        {
            Dashboard = dashboard,

            Type = WidgetType.RadioButton,
            Position = new WidgetPosition
            {
                X = 0,
                Y = 1,
                Width = 5,
                Height = 2,
            },
            Layout = new WidgetLayout
            {
                Icon = "american-football-outline",
                Name = "Mode",
            },
            Operation = operation,
            WidgetEnabled = true,
            WidgetConfiguration = JsonSerializer.Serialize(radioButtonOptions),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Widgets.AddAsync(switchStateWidget);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }
    private async Task<Guid> AddPicoLampBrightnes(Broker broker, Dashboard dashboard)
    {
        var operation = await CreateOperationWithSubscribtion(
            "Jasność",
           dashboard.Device,
           broker,
           "update_mode",
           "{\"jsonFieldName\": [\"brightness\"], \"isJson\": true, \"numericTypeCheck\": true , \"minValue\": 0, \"maxValue\": 1}",
           OperationType.NumberValue);

        var widgets = new List<Widget>()
        {
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.RadioButton,
                Position = new WidgetPosition
                {
                    X = 0,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Low Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"0.1\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.RadioButton,
                Position = new WidgetPosition
                {
                    X = 2,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Medium Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"0.5\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.RadioButton,
                Position = new WidgetPosition
                {
                    X = 3,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Big Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"1\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            }
        };

        await _deviceContext.Widgets.AddRangeAsync(widgets);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }

    #endregion

    #region Plant Monitor

    protected async Task<IDictionary<string, Guid>> CreatePlantMonitor(Broker broker, Guid user, Guid home, Guid roomId)
    {
        var device = await CreateDevice(user, home, "Plant Monitor", roomId);
        var dashboard = await CreateDashboard(device);

        var dhtMap = await AddPlantMonitorDHT(broker, dashboard, device);
        var humidity = await AddPlantMonitorHumidity(broker, dashboard, device);
        var isolation = await AddPlantMonitorInsolation(broker, dashboard, device);
        
        dhtMap.Add("humidity", humidity);
        dhtMap.Add("isolation", isolation);
        
        await _deviceContext.SaveChangesAsync();

        _logger.LogInformation("Device: Pico Lamp created for user {user}.", seedUser.Email);

        return dhtMap;
    }
    private async Task<Guid> AddPlantMonitorInsolation(Broker broker, Dashboard dashboard, Device device)
    {
        var moistureOperation = await CreateOperationWithSubscribtion(
            "Naświetlenie is 4",
            device,
            broker,
            "plantMonitor/light/is/4/insolation",
            "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": true}",
            OperationType.NumberValue);

        var widgets = new List<Widget>()
        {
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.ValueDisplay,
                Position = new WidgetPosition
                {
                    X = 1,
                    Y = 6,
                    Width = 3,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Insolation",
                },
                Operation = moistureOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"defaultDisplay\": \"?\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            }
        };

        await _deviceContext.Widgets.AddRangeAsync(widgets);
        await _deviceContext.SaveChangesAsync();
        return moistureOperation.Id;
    }
    private async Task<Guid> AddPlantMonitorHumidity(Broker broker, Dashboard dashboard, Device device)
    {
        var moistureOperation = await CreateOperationWithSubscribtion("Nawodnienie",
            device,
            broker,
            "plantMonitor/soil/gravity_v1/3/moisture",
            "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": true}",
            OperationType.NumberValue);

        var widgets = new List<Widget>()
        {
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.ValueDisplay,
                Position = new WidgetPosition
                {
                    X = 1,
                    Y = 4,
                    Width = 3,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Moisture",
                },
                Operation = moistureOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"defaultDisplay\": \"?\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            }
        };

        await _deviceContext.Widgets.AddRangeAsync(widgets);
        await _deviceContext.SaveChangesAsync();

        return moistureOperation.Id;
    }
    private async Task<IDictionary<string, Guid>> AddPlantMonitorDHT(Broker broker, Dashboard dashboard, Device device)
    {
        var dhtAvabilityOperation = await CreateOperationWithSubscribtion("Dostępnośc czujnika DHT", device,
            broker,
            "plantMonitor/air/dht11/1/availability",
            "{\"jsonFieldName\": [\"value\"], \"isJson\": true}",
            OperationType.TextValue);

        var dhtHumidityOperation = await CreateOperationWithSubscribtion("DHT Wilgoć", device,
            broker,
            "plantMonitor/air/dht11/1/humidity",
            "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": true}",
            OperationType.NumberValue);

        var dhtTemperatureOperation = await CreateOperationWithSubscribtion("DHT Temperatura",
            device,
            broker,
            "plantMonitor/air/dht11/1/temperature",
            "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": true}",
            OperationType.NumberValue);

        var dhtTemperatureUnitOperation = await CreateOperationWithSubscribtion("Jednostka Temperatury DHT",
            device,
            broker,
            "plantMonitor/air/dht11/1/temperature/unit",
            "{\"jsonFieldName\": [\"unit\"], \"isJson\": true}",
            OperationType.TextValue);


        var widgets = new List<Widget>()
        {
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.Switch,
                Position = new WidgetPosition
                {
                    X = 0,
                    Y = 0,
                    Width = 2,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "DHT Working",
                },
                Operation = dhtAvabilityOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"onValue\": \"on\", \"offValue\": \"off\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.ValueDisplay,
                Position = new WidgetPosition
                {
                    X = 0,
                    Y = 1,
                    Width = 3,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "DHT Temp",
                },
                Operation = dhtTemperatureOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"defaultDisplay\": \"?\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.ValueDisplay,
                Position = new WidgetPosition
                {
                    X = 3,
                    Y = 1,
                    Width = 2,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Unit",
                },
                Operation = dhtTemperatureUnitOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"defaultDisplay\": \"C\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.ValueDisplay,
                Position = new WidgetPosition
                {
                    X = 0,
                    Y = 2,
                    Width = 3,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "DHT Hum",
                },
                Operation = dhtHumidityOperation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"defaultDisplay\": \"?\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
        };

        await _deviceContext.Widgets.AddRangeAsync(widgets);
        await _deviceContext.SaveChangesAsync();

        return new Dictionary<string, Guid>
        {
            { "dhtAvailability", dhtAvabilityOperation.Id }, { "dhtHumidity", dhtHumidityOperation.Id },
            { "dhtTemperature", dhtTemperatureOperation.Id }, { "dhtTemperatureUnit", dhtTemperatureUnitOperation.Id }
        };

    }

    #endregion

    #region Pico Controller

    protected async Task<IDictionary<string, Guid>> CreatePicoController(Broker broker, Guid user, Guid home)
    {
        var device = await CreateDevice(user, home, "Pico Controller");
        var dashboard = await CreateDashboard(device);

        var stateOperation = await AddPicoControllerStateOperation(broker, device);
        var picoBrightness = await AddPicoControllerBrightness(broker, dashboard);
        var picoModes = await AddPicoControllerModes(broker, dashboard);

        return new Dictionary<string, Guid>
        {
            { "state", stateOperation }, { "brightness", picoBrightness }, { "modes", picoModes }
        };
    }

    private async Task<Guid> AddPicoControllerModes(Broker broker, Dashboard dashboard)
    {
        var operation = await CreateOperationWithSubscribtion(
            "Tryby działania",
            dashboard.Device,
            broker,
            "controller",
            "{\"jsonFieldName\": [\"mode\"], \"isJson\": true}",
            OperationType.IntegerValue);

        var radioButtonOptions = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption()
                {
                    Order = 1,
                    Icon = "bulb-outline",
                    Name = "White",
                    Value = "0",
                },
                new RadioButtonOption()
                {
                    Order = 2,
                    Icon = "bulb-outline",
                    Name = "Color",
                    Value = "1",
                },
                new RadioButtonOption()
                {
                    Order = 3,
                    Icon = "bulb-outline",
                    Name = "RGB",
                    Value = "2",
                },
                new RadioButtonOption()
                {
                    Order = 4,
                    Icon = "bulb-outline",
                    Name = "Party",
                    Value = "3",
                }
            ]
        };

        var switchStateWidget = new Widget
        {
            Dashboard = dashboard,

            Type = WidgetType.RadioButton,
            Position = new WidgetPosition
            {
                X = 0,
                Y = 1,
                Width = 5,
                Height = 2,
            },
            Layout = new WidgetLayout
            {
                Icon = "american-football-outline",
                Name = "Mode",
            },
            Operation = operation,
            WidgetEnabled = true,
            WidgetConfiguration = JsonSerializer.Serialize(radioButtonOptions),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        await _deviceContext.Widgets.AddAsync(switchStateWidget);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }

    private async Task<Guid> AddPicoControllerBrightness(Broker broker, Dashboard dashboard)
    {
        var operation = await CreateOperationWithSubscribtion(
            "Jasność",
            dashboard.Device,
            broker,
           "controller",
           "{\"jsonFieldName\": [\"brightness\"], \"isJson\": true, \"numericTypeCheck\": true, \"minValue\": 0, \"maxValue\": 1}",
           OperationType.NumberValue);

        var widgets = new List<Widget>()
        {
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.Button,
                Position = new WidgetPosition
                {
                    X = 0,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Low Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"0.1\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.Button,
                Position = new WidgetPosition
                {
                    X = 2,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Medium Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"0.5\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            },
            new()
            {
               Dashboard = dashboard,

                Type = WidgetType.Button,
                Position = new WidgetPosition
                {
                    X = 3,
                    Y = 4,
                    Width = 1,
                    Height = 1,
                },
                Layout = new WidgetLayout
                {
                    Icon = "bulb-outline",
                    Name = "Big Bright",
                },
                Operation = operation,
                WidgetEnabled = true,
                WidgetConfiguration = "{\"buttonPayload\": \"1\"}",

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            }
        };

        await _deviceContext.Widgets.AddRangeAsync(widgets);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }

    private async Task<Guid> AddPicoControllerStateOperation(Broker broker, Device device)
    {
        var operation = await CreateOperationWithSubscribtion(
                   "Włącznik",
                  device,
                  broker,
                  "controller",
                  "{\"jsonFieldName\": [\"working\"], \"isJson\": true}",
                  OperationType.BooleanValue);

        device.Tile.OperationId = operation.Id;
        device.Tile.Operation = operation;
        device.Tile.Type = DeviceTileType.Switch;

        _deviceContext.Update(device);
        await _deviceContext.SaveChangesAsync();

        return operation.Id;
    }

    #endregion

    #region Automations

    protected async Task<Automation> CreateTurnOnLamp(Guid lampStateOperation, Guid brightnessOperation,
        Guid lampModeOperation, Guid homeId)
    {

        var conditions = new List<AutomationCondition>
        {
            new()
            {
                OperationId = lampStateOperation,
                ConditionType = AutomationConditionType.NumberCondition,
                ConditionConfiguration = JsonDocument.Parse("{\"minValue\":  1, \"maxValue\":  1}")
            },
            
            new()
            {
                OperationId = brightnessOperation,
                ConditionType = AutomationConditionType.NumberCondition,
                ConditionConfiguration = JsonDocument.Parse("{\"maxValue\":  60}")
            }
        };

        var results = new List<AutomationResult>
        {
            new()
            {
                OperationId = lampStateOperation,
                ValueToSend = "0"
            },
            
            new()
            {
                OperationId = lampModeOperation,
                ValueToSend = "1"
            }
        };

        var automation = new Automation
        {
            HomesReferenceId = homeId,
         
            Name = "Make Light",
            Icon = "bulb-outline",
            
            ConditionsConnector = AutomationConditionConnector.And,
            IsEnabled = true,
            Conditions = conditions,
            Results = results
        };

        await CreateAutomation(automation);

        return automation;
    }
    
    protected async Task<Automation> CreateTurnOnLampOnMovement(Guid lampStateOperation, Guid movement,
        Guid lampModeOperation, Guid brightnessOperation, Guid homeId)
    {

        var conditions = new List<AutomationCondition>
        {
            new()
            {
                OperationId = lampStateOperation,
                ConditionType = AutomationConditionType.NumberCondition,
                ConditionConfiguration = JsonDocument.Parse("{\"minValue\":  1, \"maxValue\":  1}")
            },
            
            new()
            {
                OperationId = movement,
                ConditionType = AutomationConditionType.TextCondition,
                ConditionConfiguration = JsonDocument.Parse("{\"requiredValue\":  \"detected\"}")
            },
            
            new()
            {
                OperationId = brightnessOperation,
                ConditionType = AutomationConditionType.NumberCondition,
                ConditionConfiguration = JsonDocument.Parse("{\"maxValue\":  10}")
            }
        };

        var results = new List<AutomationResult>
        {
            new()
            {
                OperationId = lampStateOperation,
                ValueToSend = "0"
            },
            
            new()
            {
                OperationId = lampModeOperation,
                ValueToSend = "3"
            }
        };

        var automation = new Automation
        {
            HomesReferenceId = homeId,

            Name = "Make Light when guest came",
            Icon = "cog-outline",

            ConditionsConnector = AutomationConditionConnector.Or,
            IsEnabled = true,
            Conditions = conditions,
            Results = results
        };

        await CreateAutomation(automation);

        return automation;
    }
    
    

    #endregion

    #region IDisposable

    public override void Dispose()
    {
        base.Dispose();
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }

    #endregion
}
