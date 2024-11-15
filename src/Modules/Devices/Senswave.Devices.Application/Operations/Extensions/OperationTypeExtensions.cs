using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Operations.Extensions;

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

    public static List<OperationType> GetOperationsExcept(this OperationType type) => Enum
        .GetValues(typeof(OperationType))
        .Cast<OperationType>()
        .Where(x => x != type)
        .ToList();

    public static List<object[]> GetOperationsObjectArrayExcept(this OperationType type) => type
        .GetOperationsExcept()
        .Select(type => new object[] { type })
        .ToList();

    public static List<OperationType> GetOperationsExcept(this List<OperationType> types) => Enum
        .GetValues(typeof(OperationType))
        .Cast<OperationType>()
        .Where(type => !types.Contains(type))
        .ToList();

    public static List<object[]> GetOperationsObjectArrayExcept(this List<OperationType> types) => types
        .GetOperationsExcept()
        .Select(type => new object[] { type })
        .ToList();
}
