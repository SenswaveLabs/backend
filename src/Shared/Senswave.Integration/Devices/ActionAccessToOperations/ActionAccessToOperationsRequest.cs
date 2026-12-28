namespace Senswave.Integration.Devices.ActionAccessToOperations;

public record ActionAccessToOperationsRequest
{
    public required Guid HomeId { get; init; }
    public Guid UserId { get; set; } = Guid.Empty;
    public HashSet<Guid> OperationIds { get; set; } = [];
}
