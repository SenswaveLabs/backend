using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using Senswave.Devices.Domain.Operations.Types.Integer;

namespace Senswave.Devices.Domain.Operations.Extensions;

public static class OperationExtensions
{
    public static BaseOperation ToOperationImplementation(this Operation operation) => operation.Type switch
    {
        OperationType.BooleanValue => operation.AsBooleanOperation(),
        OperationType.IntegerValue => operation.AsIntegerOperation(),
        _ => throw new InvalidOperationException("Invalid operation type"),
    };
}
