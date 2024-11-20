using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class BaseWidget
{
    public virtual bool IsOperationTypeSupported(OperationType operationType) 
        => AllowedOperationTypes().Contains(operationType);

    protected abstract List<OperationType> AllowedOperationTypes();
    public abstract string AssembleValue(string value, string currentValue);
}
