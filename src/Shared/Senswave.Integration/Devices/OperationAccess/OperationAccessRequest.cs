namespace Senswave.Integration.Devices.OperationPrivilege;

public record OperationAccessRequest
{
    public IList<Guid> OperationIds { get; set; } = [];
    
    public string PrivilegeType { get; set; } = string.Empty;
    
    public Guid UserId { get; set; } = Guid.Empty;
}