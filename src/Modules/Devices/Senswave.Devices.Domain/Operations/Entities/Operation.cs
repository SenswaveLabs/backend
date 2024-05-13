using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Entities;

public class Operation : AuditableEntity
{
    public Guid DataReferenceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsJsonMatch { get; set; }
    public OperationType OperationType { get; set; }
    public string OperationConfiguration { get; set; } = string.Empty;

    public IList<OperationValue> OperationValues { get; set; } = [];

    // TODO: Should be removed
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;
}
