using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Widgets.Types;

public interface IWidget
{
    bool IsOperationTypeSupported(OperationType operationType);
    List<OperationType> AllowedOperationTypes();
}
