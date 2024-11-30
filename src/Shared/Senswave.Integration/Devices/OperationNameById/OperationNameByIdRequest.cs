namespace Senswave.Integration.Devices.OperationNameById;

public record OperationNameByIdRequest()
{
    public ISet<Guid> OperationIds { get; set; }
}