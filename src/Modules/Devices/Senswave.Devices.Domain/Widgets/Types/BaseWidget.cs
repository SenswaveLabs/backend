using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class BaseWidget
{
    public virtual bool IsOperationTypeSupported(OperationType operationType) 
        => AllowedOperationTypes().Contains(operationType);

    protected abstract List<OperationType> AllowedOperationTypes();
    public abstract string AssembleValue(string value, string currentValue);

    public abstract JsonObject ToDisplay(Operation operation);
}
