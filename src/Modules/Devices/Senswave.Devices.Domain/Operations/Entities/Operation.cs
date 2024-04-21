using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Entities;

public class Operation : AuditableEntity
{
    public Guid DataReferenceId { get; set; }

    public bool IsJsonMatch { get; set; }
    public OperationType OperationType { get; set; }
    public string OperationConfiguration { get; set; } = string.Empty;

    public IList<OperationValue> OperationValues { get; set; } = [];
}
