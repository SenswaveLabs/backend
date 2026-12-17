namespace Senswave.Devices.Application.Operations.Features.DeleteOperationV2;

public class DeleteOperationV2Command : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;
}
