namespace Senswave.Integration.Devices.OperationAccess;

public record ActionAccessToOperationsRequest
{
    public Guid UserId { get; set; } = Guid.Empty;
    public ISet<Guid> OperationIds { get; set; }
}