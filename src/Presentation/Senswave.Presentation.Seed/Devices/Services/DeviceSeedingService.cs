using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Dashboards.CreateDashboard;
using Senswave.Devices.Api.Dashboards.SetWidgetOnDashboard;
using Senswave.Devices.Api.Devices.CreateDevice;
using Senswave.Devices.Api.Devices.UpdateDevice;
using Senswave.Devices.Api.Operations.CreateOperation;
using Senswave.Devices.Api.Widgets.Features.CreateWidget;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.DisplayNumber;
using Senswave.Presentation.Seed.Devices.Clients;
using Senswave.Presentation.Seed.Devices.Interfaces;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Presentation.Seed.Devices.Services;

public class DeviceSeedingService(
    IDeviceClient deviceClient,
    IDashboardClient dashboardClient,
    IWidgetClient widgetClient,
    IOperationClient operationClient,
    ILogger<DeviceSeedingService> logger) : IDeviceSeedingService
{
    public async Task<Result> SeedEmptyDevice(string accessToken, Guid homeId)
    {
        try
        {
            var createDeviceRquest = new CreateDeviceRequest
            {
                HomeId = homeId,
                Name = "Empty Device",
                Icon = "infinite-outline",
                
            };

            var deviceRespnse = await deviceClient.CreateDevice(accessToken, createDeviceRquest);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Error seeding Empty Device.");
            return Result.Failure();
        }
    }

    public async Task<Result> SeedDetector(string accessToken, Guid homeId)
    {
        try
        {
            var createDeviceRquest = new CreateDeviceRequest
            {
                HomeId = homeId,
                Name = "Movement Detector",
                Icon = "radio-outline"
            };

            var deviceRespnse = await deviceClient.CreateDevice(accessToken, createDeviceRquest);

            var stateOperationRequest = new CreateOperationRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Detector State",
                Type = OperationType.BooleanValue.FromOperationType(),
                Topic = "detector/state",
                Configuration = new() 
                {
                    ["jsonNames"]=new JsonArray("detected"),
                    ["isJson"]=true
                }
            };

            var dectectorStateOperation = await operationClient.CreateOperation(accessToken, stateOperationRequest);

            var updateDeviceRequest = new UpdateDeviceRequest
            {
                Type = DeviceTileType.Switch.FromDeviceTileType(),
                OperationId = dectectorStateOperation.Id
            };

            await deviceClient.PatchDevice(accessToken, deviceRespnse.Id, updateDeviceRequest);

            var detectionOperationRequest = new CreateOperationRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Detector State",
                Type = OperationType.BooleanValue.FromOperationType(),
                Topic = "detector/state",
                Configuration = new() 
                {
                    ["jsonNames"]=new JsonArray("detected"),
                    ["isJson"]=true
                }
            };

            var detectionOperationResponse = await operationClient.CreateOperation(accessToken, stateOperationRequest);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Error seeding Detector.");
            return Result.Failure();
        }
    }

    public async Task<Result> SeedPicoController(string accessToken, Guid homeId)
    {
        try
        {
            var createDeviceRquest = new CreateDeviceRequest
            {
                HomeId = homeId,
                Name = "Pico Controller",
                Icon = "radio-outline"
            };

            // new DeviceCreatedResponse { Id = Guid.Parse("0179809b-ae58-4c1a-9727-16159a715240") };
            var deviceRespnse = await deviceClient.CreateDevice(accessToken, createDeviceRquest);

            var dashboardRequest = new CreateDashboardRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Pico Controller",
                Icon = "radio-outline",
                Configuration = new()
                {
                    ["columns"] = 4,
                    ["rows"] = 6
                }
            };

            var dashboardResponse = await dashboardClient.CreateDashboard(accessToken, dashboardRequest);

            // State

            var stateOperationRequest = new CreateOperationRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Controller State",
                Type = OperationType.BooleanValue.FromOperationType(),
                Topic = "controller",
                Configuration = new() 
                { 
                    ["jsonNames"]=new JsonArray("working"), 
                    ["isJson"]=true 
                }
            };

            var stateOperation = await operationClient.CreateOperation(accessToken, stateOperationRequest);

            var updateDeviceRequest = new UpdateDeviceRequest
            {
                Type = DeviceTileType.Switch.FromDeviceTileType(),
                OperationId = stateOperation.Id,
            };

            await deviceClient.PatchDevice(accessToken, deviceRespnse.Id, updateDeviceRequest);

            // Mode

            var modeOperationRequest = new CreateOperationRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Controller Mode",
                Type = OperationType.IntegerValue.FromOperationType(),
                Topic = "controller",
                Configuration = new() { ["jsonNames"]=new JsonArray("mode"), ["isJson"]=true }
            };

            var modeOperation = await operationClient.CreateOperation(accessToken, modeOperationRequest);

            /* Radio Button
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
                        Icon = "color-palette-outline",
                        Name = "Color",
                        Value = "1",
                    },
                    new RadioButtonOption()
                    {
                        Order = 3,
                        Icon = "color-filter-outline",
                        Name = "RGB",
                        Value = "2",
                    },
                    new RadioButtonOption()
                    {
                        Order = 4,
                        Icon = "flash-outline",
                        Name = "Party",
                        Value = "3",
                    }
                ]
            };

            var radioButtonData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(radioButtonOptions))!;

            var createWidgetRequest = new CreateWidgetRequest
            {
                Name = "Controller Mode",
                Type = WidgetType.RadioButton.FromWidgetType(),
                Configuration = radioButtonData,
                OperationId = modeOperation.Id
            };

            var widgetResponse = await widgetClient.CreateWidget(accessToken, createWidgetRequest); */

            var createModeDisplayNumberOptions = new DisplayNumberWidgetConfiguration()
            {
                Unit = "mode"
            };

            var createModeDisplayNumberSerializedData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(createModeDisplayNumberOptions))!;

            var createModeDisplayNumberRequest = new CreateWidgetRequest
            {
                Name = "Mode",
                Type = WidgetType.DisplayNumber.FromWidgetType(),
                Configuration = createModeDisplayNumberSerializedData,
                OperationId = modeOperation.Id
            };

            var createModeDisplayNumberResponse = await widgetClient.CreateWidget(accessToken, createModeDisplayNumberRequest);

            var setModeDisplayNumbertOnDashboard = new SetWidgetOnDashboardRequest
            {
                Row = 3,
                Column = 0,
                RowSpan = 1,
                ColumnSpan = 1,
                WidgetId = createModeDisplayNumberResponse.Id
            };

            await dashboardClient.SetWidgetOnDashboard(accessToken, dashboardResponse.Id, setModeDisplayNumbertOnDashboard);

            // Brightness

            var brightnessOperationRequest = new CreateOperationRequest
            {
                DeviceId = deviceRespnse.Id,
                Name = "Controller Brightness",
                Type = OperationType.NumberValue.FromOperationType(),
                Topic = "controller",
                Configuration = new()
                {
                    ["jsonNames"] = new JsonArray("brightness"),
                    ["isJson"] = true,
                    ["numericTypeCheck"] = true,
                    ["minValue"] = 0,
                    ["maxValue"] = 1
                }
            };

            var brightnessOperation = await operationClient.CreateOperation(accessToken, brightnessOperationRequest);

            /* Slider
            var sliderOptions = new JsonObject();

            var sliderData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(sliderOptions))!;

            var createSliderWidgetRequest = new CreateWidgetRequest
            {
                Name = "Controller Brightness",
                Type = WidgetType.Slider.FromWidgetType(),
                Configuration = sliderData,
                OperationId = brightnessOperation.Id
            };

            var createSliderWidgetResponse = await widgetClient.CreateWidget(accessToken, createSliderWidgetRequest);*/

            var createBrightnessDisplayNumberOptions = new DisplayNumberWidgetConfiguration()
            {
                Unit = "%"
            };

            var createBrightnessDisplayNumberSerializedData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(createBrightnessDisplayNumberOptions))!;

            var createBrightnessDisplayNumberRequest = new CreateWidgetRequest
            {
                Name = "Mode",
                Type = WidgetType.DisplayNumber.FromWidgetType(),
                Configuration = createBrightnessDisplayNumberSerializedData,
                OperationId = brightnessOperation.Id
            };

            var createBrightnessDisplayNumberResponse = await widgetClient.CreateWidget(accessToken, createBrightnessDisplayNumberRequest);

            var setBrightnessDisplayNumberOnDashboard = new SetWidgetOnDashboardRequest
            {
                Row = 3,
                Column = 2,
                RowSpan = 1,
                ColumnSpan = 1,
                WidgetId = createBrightnessDisplayNumberResponse.Id
            };

            await dashboardClient.SetWidgetOnDashboard(accessToken, dashboardResponse.Id, setBrightnessDisplayNumberOnDashboard);

            // Max Light

            var buttonOptions = new ButtonWidgetConfiguration
            {
                Value = JsonValue.Create(1)
            };

            var buttonData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(buttonOptions))!;

            var createButtonWidgetRequest = new CreateWidgetRequest
            {
                Name = "Max. Light",
                Type = WidgetType.Button.FromWidgetType(),
                Configuration = buttonData,
                OperationId = brightnessOperation.Id
            };

            var buttonResponse = await widgetClient.CreateWidget(accessToken, createButtonWidgetRequest);

            var setButtonWidgetOnDashboard = new SetWidgetOnDashboardRequest
            {
                Row = 0,
                Column = 0,
                RowSpan = 1,
                ColumnSpan = 2,
                WidgetId = buttonResponse.Id
            };

            await dashboardClient.SetWidgetOnDashboard(accessToken, dashboardResponse.Id, setButtonWidgetOnDashboard);

            // Half Light

            buttonOptions.Value = JsonValue.Create(0.5);

            var buttonHalfData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(buttonOptions))!;

            var createHalfButtonWidgetRequest = new CreateWidgetRequest
            {
                Name = "Half Light",
                Type = WidgetType.Button.FromWidgetType(),
                Configuration = buttonHalfData,
                OperationId = brightnessOperation.Id
            };

            var halfButtonResponse = await widgetClient.CreateWidget(accessToken, createHalfButtonWidgetRequest);

            var setHalfButtonWidgetOnDashboard = new SetWidgetOnDashboardRequest
            {
                Row = 1,
                Column = 1,
                RowSpan = 1,
                ColumnSpan = 2,
                WidgetId = halfButtonResponse.Id
            };

            await dashboardClient.SetWidgetOnDashboard(accessToken, dashboardResponse.Id, setHalfButtonWidgetOnDashboard);

            // Min Light

            buttonOptions.Value = JsonValue.Create(0.1);

            var buttonMinData = JsonSerializer.Deserialize<JsonObject>(JsonSerializer.Serialize(buttonOptions))!;

            var createDeadButtonWidgetRequest = new CreateWidgetRequest
            {
                Name = "Min. Light",
                Type = WidgetType.Button.FromWidgetType(),
                Configuration = buttonMinData,
                OperationId = brightnessOperation.Id
            };

            var deadButtonResponse = await widgetClient.CreateWidget(accessToken, createDeadButtonWidgetRequest);

            var setDeadButtonWidgetOnDashboard = new SetWidgetOnDashboardRequest
            {
                Row = 2,
                Column = 2,
                RowSpan = 1,
                ColumnSpan = 2,
                WidgetId = deadButtonResponse.Id
            };

            await dashboardClient.SetWidgetOnDashboard(accessToken, dashboardResponse.Id, setDeadButtonWidgetOnDashboard);


            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Error seeding Pico Controller.");
            return Result.Failure();
        }
    }

    public async Task<Result> SeedPlantMonitor(string accessToken, Guid homeId)
    {
        try
        {
            var createDeviceRquest = new CreateDeviceRequest
            {
                HomeId = homeId,
                Name = "Plant Monitor",
                Icon = "leaf-outline"
            };

            var deviceRespnse = await deviceClient.CreateDevice(accessToken, createDeviceRquest);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}] Error seeding Plant Monitor.");
            return Result.Failure();
        }
    }
}
