using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Operations.Features.PutOperationValue;

public class PutOperationValueCommand : ICommand
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
    public string Value { get; set; } = string.Empty;
}
