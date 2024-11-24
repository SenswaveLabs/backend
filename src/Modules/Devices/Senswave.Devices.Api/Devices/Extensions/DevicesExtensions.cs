using Senswave.Devices.Api.Devices.Features.DisplayDtos;
using Senswave.Devices.Api.Devices.Features.GetDevice;
using Senswave.Devices.Api.Devices.Features.GetDevices;
using Senswave.Devices.Api.Devices.Features.PatchDevice;
using Senswave.Devices.Api.Devices.Features.PostDevice;
using Senswave.Devices.Api.Devices.Features.TileAction;
using Senswave.Devices.Application.Devices.Features.GetDevices;
using Senswave.Devices.Application.Devices.Features.PatchDevice;
using Senswave.Devices.Application.Devices.Features.PostDevice;
using Senswave.Devices.Application.Devices.Features.TileAction;
using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Api.Devices.Extensions;


internal static class DevicesExtensions
{
    public static DisplayDeviceListDto ToResponse(this List<DisplayDeviceModel> models) => new()
    {
        Items = models.Select(x => x.ToDto()).ToList()
    };

    public static DisplayDeviceDto ToDto(this DisplayDeviceModel model) => new()
    {
        Id = model.Id,
        RoomId = model.RoomId,
        Icon = model.Icon,
        Name = model.Name,
        Display = model.Display,
        Type = model.Type.FromDeviceTileType(),
        CreatedAtUtc = model.CreatedAtUtc,
        UpdatedAtUtc = model.UpdatedAtUtc,
    };

    public static DeviceTileActionCommand ToCommand(this DeviceTileActionDto dto, Guid userId, Guid deviceId) => new()
    {
        DeviceId = deviceId,
        UserId = userId,
        Value = dto.Value
    };

    public static DeviceDto ToDto(this Device device) => new()
    {
        Id = device!.Id,
        Icon = device.Icon,
        Name = device.Name,
        Tile = new DeviceTileDto
        {
            Configuration = device.Tile.Configuration,
            Type = device.Tile.Type.FromDeviceTileType(),
            OperationId = device.Tile.OperationId.ToString() ?? string.Empty,
        },
        RoomId = device.RoomReferenceId
    };

    public static DeviceListItemDto ToDto(this ListDeviceModel device)
    {
        OperationDto? operationDto = null;

        if (device.Operation != null)
        {
            operationDto = new OperationDto
            {
                Type = device.Operation.OperationType.FromOperationType(),
                Value = device.OperationValue?.Value ?? string.Empty
            };
        }

        return new DeviceListItemDto
        {
            Id = device.Device.Id,
            Icon = device.Device.Icon,
            Name = device.Device.Name,
            RoomId = device.Device.RoomReferenceId ?? Guid.Empty,
            Tile = new DeviceTileListDto
            {
                Type = device.Device.Tile.Type.FromDeviceTileType(),
                Operation = operationDto
            }
        };
    }

    public static PostDeviceCommand ToCommand(this PostDeviceDto dto, Guid userId) => new()
    {
        HomeId = dto.HomeId,
        RoomId = dto.RoomId,
        Icon = dto.Icon,
        Name = dto.Name,
        UserId = userId,
    };

    public static PatchDeviceCommand ToCommand(this PatchDeviceDto dto, Guid userId, Guid deviceID) => new()
    {
        DeviceId = deviceID,
        OwnerId = userId,
        RoomId = dto.RoomId,

        Icon = dto.Icon,
        Name = dto.Name,

        OperationId = dto.OperationId,
        Type = dto.Type.ToDeviceTileType(),
        Configuration = dto.Configuration,
    };
}
