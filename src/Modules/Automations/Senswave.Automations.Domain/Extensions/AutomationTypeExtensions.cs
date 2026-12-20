using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Extensions;

public static class AutomationTypeExtensions
{
    public static ConditionType ToConditionType(this string value) => value switch
    {
        "Boolean" => ConditionType.Boolean,
        "Number" => ConditionType.Number,
        "Text" => ConditionType.Text,
        "Option" => ConditionType.Option,
        "" => ConditionType.Empty,
        _ => ConditionType.Invalid
    };

    public static ResultType ToResultType(this string value) => value switch
    {
        "Operation" => ResultType.Operation,
        "" => ResultType.Empty,
        _ => ResultType.Invalid
    };

    public static TriggerType ToTriggerType(this string value) => value switch
    {
        "Operation" => TriggerType.Operation,
        "" => TriggerType.Empty,
        _ => TriggerType.Invalid
    };
}
