using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Operations.Features.CreateOperation;

public class CreateOperationCommand : ICommand<Operation>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;

    public string OperationConfiguration { get; set; } = "{}";
    public OperationType Type { get; set; }
}
