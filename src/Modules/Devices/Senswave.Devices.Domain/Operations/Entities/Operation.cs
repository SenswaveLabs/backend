using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Domain.Operations.Entities;

public class Operation : AuditableEntity
{
    public Guid DataReferenceId { get; set; }
    public OperationType OperationType { get; set; }
    public string OperationValue { get; set; } = string.Empty;
}
