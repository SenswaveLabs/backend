using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Entities;

public class Operation : AuditableEntity
{
    public Device Device { get; set; }

    public Guid DataSourceReferenceId { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsJsonMatch { get; set; } // TODO: Transfer to Configuration
    public OperationType OperationType { get; set; }
    public string OperationConfiguration { get; set; } = string.Empty;

    public IList<OperationValue> OperationValues { get; set; } = [];
}
