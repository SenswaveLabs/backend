namespace Senswave.Integration.Devices.OperationAccess;

public record OperationAccessRequest
{
    public IList<Guid> OperationIds { get; set; } = [];

    public string PrivilegeType { get; set; } = string.Empty;

    public Guid UserId { get; set; } = Guid.Empty;
}