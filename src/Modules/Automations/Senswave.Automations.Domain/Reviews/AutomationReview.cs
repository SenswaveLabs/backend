using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Reviews;

public sealed record AutomationReview
{
    public static AutomationReview None => new();

    public AutomationReviewType Type { get; init; } = AutomationReviewType.None;

    public string[] DeletedOperations { get; init; } = [];

    public AutomationReview AddDeletedOperations(IEnumerable<string> names) => new()
    {
        Type = AutomationReviewType.OperationDeleted,
        DeletedOperations = [.. DeletedOperations, .. names]
    };
}
