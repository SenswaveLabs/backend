using Senswave.Abstractions.Resulting;
using Senswave.Devices.Api.Dashboards.CreateDashboard;
using Senswave.Devices.Api.Devices.CreateDevice;
using Senswave.Devices.Api.Devices.UpdateDevice;
using Senswave.Devices.Api.Operations.CreateOperation;
using Senswave.Devices.Api.Widgets.Features.CreateWidget;
using Senswave.Devices.Api.Widgets.Shared.Position;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.Types.Slider;
using Senswave.Presentation.Seed.Devices.Clients;
using Senswave.Presentation.Seed.Devices.Interfaces;
using System;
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
                Columns = 4,
                Rows = 6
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

            var createWidgetRequest = new CreateWidgetRequest
            {
                DashboardId = dashboardResponse.Id,
                Name = "Controller Mode",
                Icon = "bulb-outline",
                WidgetType = WidgetType.RadioButton.FromWidgetType(),
                WidgetConfiguration = JsonSerializer.Serialize(radioButtonOptions),
                Position = new PositionDto
                {
                    Width = 4,
                    Height = 1,
                    X = 0,
                    Y = 5
                },
                OperationId = modeOperation.Id
            };

            var widgetResponse = await widgetClient.CreateWidget(accessToken, createWidgetRequest);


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

            var sliderOptions = new SliderWidget();

            var createSliderWidgetRequest = new CreateWidgetRequest
            {
                DashboardId = dashboardResponse.Id,
                Name = "Controller Brightness",
                Icon = "bulb-outline",
                WidgetType = WidgetType.Slider.FromWidgetType(),
                WidgetConfiguration = JsonSerializer.Serialize(sliderOptions),
                Position = new PositionDto
                {
                    Width = 4,
                    Height = 1,
                    X = 0,
                    Y = 4
                },
                OperationId = brightnessOperation.Id
            };

            var createSliderWidgetResponse = await widgetClient.CreateWidget(accessToken, createSliderWidgetRequest);

            // Max Light

            var buttonOptions = new ButtonWidget
            {
                Value = "1",
            };

            var createButtonWidgetRequest = new CreateWidgetRequest
            {
                DashboardId = dashboardResponse.Id,
                Name = "Max. Light",
                Icon = "power-outline",
                WidgetType = WidgetType.Button.FromWidgetType(),
                WidgetConfiguration = JsonSerializer.Serialize(buttonOptions),
                Position = new PositionDto
                {
                    Width = 2,
                    Height = 1,
                    X = 0,
                    Y = 3
                },
                OperationId = brightnessOperation.Id
            };

            var buttonResponse = await widgetClient.CreateWidget(accessToken, createButtonWidgetRequest);

            // Half Light

            buttonOptions.Value = "0.5";

            var createHalfButtonWidgetRequest = new CreateWidgetRequest
            {
                DashboardId = dashboardResponse.Id,
                Name = "Half Light",
                Icon = "battery-half-outline",
                WidgetType = WidgetType.Button.FromWidgetType(),
                WidgetConfiguration = JsonSerializer.Serialize(buttonOptions),
                Position = new PositionDto
                {
                    Width = 2,
                    Height = 1,
                    X = 2,
                    Y = 3
                },
                OperationId = brightnessOperation.Id
            };

            var halfButtonResponse = await widgetClient.CreateWidget(accessToken, createHalfButtonWidgetRequest);

            // Min Light

            buttonOptions.Value = "0.1";

            var createDeadButtonWidgetRequest = new CreateWidgetRequest
            {
                DashboardId = dashboardResponse.Id,
                Name = "Min. Light",
                Icon = "battery-dead-outline",
                WidgetType = WidgetType.Button.FromWidgetType(),
                WidgetConfiguration = JsonSerializer.Serialize(buttonOptions),
                Position = new PositionDto
                {
                    Width = 2,
                    Height = 1,
                    X = 0,
                    Y = 2
                },
                OperationId = brightnessOperation.Id
            };

            var deadButtonResponse = await widgetClient.CreateWidget(accessToken, createDeadButtonWidgetRequest);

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
