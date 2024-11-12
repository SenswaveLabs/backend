using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Api.Operations.Extensions;

public static class OperationTypeExtensions
{
    public static OperationType ToOperationType(this string type) => type switch
    {
        "NumberValue" => OperationType.NumberValue,
        "BooleanValue" => OperationType.BooleanValue,
        "TextValue" => OperationType.TextValue,
        "IntegerValue" => OperationType.IntegerValue,
        "" => OperationType.Empty,
        _ => OperationType.Invalid
    };

    public static string FromOperationType(this OperationType type) => type switch
    {
        OperationType.NumberValue => "NumberValue",
        OperationType.BooleanValue => "BooleanValue",
        OperationType.TextValue => "TextValue",
        OperationType.IntegerValue => "IntegerValue",
        _ => "",
    };
}
