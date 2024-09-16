using Senswave.Devices.Api.Devices.Contracts.GetDevices;
using Senswave.Devices.Api.Devices.Contracts.PatchDevice;
using Senswave.Devices.Api.Devices.Contracts.PostDevice;
using Senswave.Devices.Api.Devices.Features.CommonDto;
using Senswave.Devices.Application.Devices.Features.PatchDevice;
using Senswave.Devices.Application.Devices.Features.PostDevice;
using Senswave.Devices.Domain.Devices.Entities;


namespace Senswave.Devices.Api.Devices.Extensions;

internal static class DevicesExtensions
{
    public static DeviceDto ToDto(this Device device)
    {
        var lastOperationValue = device?.StateOperation?.OperationValues
            .OrderBy(x => x.ProcessedAtUtc)
            .LastOrDefault();

        var operationDto = lastOperationValue != null ? new OperationDTO
        {
            Id = device!.StateOperation!.Id,
            Type = nameof(device.StateOperation.OperationType),
            Value = lastOperationValue.Value,
            ProcessedAtUtc = lastOperationValue.ProcessedAtUtc,
        } : null;

        return new DeviceDto
        {
            Id = device!.Id,
            Icon = device.View.Icon,
            Name = device.View.Name,
            Operation = operationDto,
            RoomId = device.RoomReferenceId
        };
    }

    public static PostDeviceCommand ToCommand(this PostDeviceDto postDeviceDto, Guid userId)
    {
        return new PostDeviceCommand
        {
            HomeId = postDeviceDto.HomeId,
            RoomId = postDeviceDto.RoomId,
            Icon = postDeviceDto.Icon,
            Name = postDeviceDto.Name,
            UserId = userId,
        };
    }

    public static PatchDeviceCommand ToCommand(this PatchDeviceDto dto, Guid userId, Guid deviceID)
    {
        return new PatchDeviceCommand
        {
            DeviceId = deviceID,
            OwnerId = userId,
            HomeId = dto.HomeId,
            RoomId = dto.RoomId,

            Icon = dto.Icon,
            Name = dto.Name
        };
    }
}
