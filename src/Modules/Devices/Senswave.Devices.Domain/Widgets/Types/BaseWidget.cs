using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class BaseWidget
{
    protected abstract List<OperationType> AllowedOperationTypes();

    public virtual bool IsOperationTypeSupported(OperationType operationType) 
        => AllowedOperationTypes().Contains(operationType);
}
