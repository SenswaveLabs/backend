namespace Senswave.Integration.Devices.OperationAccess;

public record OperationAccessRequest
{
    public ISet<Guid> OperationIds { get; set; }

    public string PrivilegeType { get; set; } = string.Empty;

    public Guid UserId { get; set; } = Guid.Empty;
}