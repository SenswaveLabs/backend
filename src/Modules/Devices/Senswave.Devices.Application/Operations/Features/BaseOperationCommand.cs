using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Application.Operations.Features;

public class BaseOperationCommand : ICommand<Guid>
{
    public string OperationConfiguration { get; set; }
    public OperationType Type { get; set; }
    public bool IsJsonMatch { get; set; }
}
