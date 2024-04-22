using Senswave.Devices.Api.Devices.Contracts.GetDevices;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Api.Devices.Extensions;

internal static class DevicesExtensions
{
    public static DeviceDTO ToListItemDto(this Device device)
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

        return new DeviceDTO
        {
            Id = device!.Id,
            Icon = device.View.Icon,
            Name = device.View.Name,
            Operation = operationDto,
        };
    }
}
