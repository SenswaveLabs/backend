namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

/// <summary>
/// Changes an operation. A property left as <c>null</c> keeps its current value.
/// The type and the settings that give a value its meaning cannot change.
/// </summary>
public class UpdateOperationCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid OperationId { get; set; } = Guid.Empty;

    public string? Name { get; set; }

    public Guid? DataSourceReferenceId { get; set; }
    public string? Topic { get; set; }

    public bool? IsJson { get; set; }
    public string[]? JsonNames { get; set; }
    public bool? SaveOnUserAction { get; set; }
}
