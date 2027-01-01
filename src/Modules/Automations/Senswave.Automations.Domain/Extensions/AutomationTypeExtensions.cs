using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Reviews;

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

    public static string ToDescription(this AutomationReview review) => review.Type switch
    {
        AutomationReviewType.OperationDeleted => $"Deleted operations: {string.Join(", ", review.DeletedOperations)}.",
        _ => string.Empty
    };
}
