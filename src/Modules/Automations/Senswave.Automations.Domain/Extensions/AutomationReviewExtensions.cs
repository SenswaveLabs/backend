using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Extensions;

public static class AutomationReviewExtensions
{
    private const string DeletedOperationsPrefix = "Deleted operations: ";
    private const string NamesSeparator = ", ";

    /// <summary>
    /// Disables the automation and lists the deleted operations in the review description.
    /// Names already listed are not added again. Conditions and results are kept.
    /// </summary>
    public static void MarkOperationsDeleted(this Automation automation, IEnumerable<string> operationNames)
    {
        var names = automation.ReviewType == AutomationReviewType.OperationDeleted
            ? ParseDeletedOperationNames(automation.ReviewDescription)
            : [];

        foreach (var name in operationNames.Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            if (!names.Contains(name))
                names.Add(name);
        }

        automation.IsEnabled = false;
        automation.ReviewType = AutomationReviewType.OperationDeleted;
        automation.ReviewDescription = Truncate($"{DeletedOperationsPrefix}{string.Join(NamesSeparator, names)}.");
    }

    public static void ClearReview(this Automation automation)
    {
        automation.ReviewType = AutomationReviewType.None;
        automation.ReviewDescription = string.Empty;
    }

    private static List<string> ParseDeletedOperationNames(string description)
    {
        if (!description.StartsWith(DeletedOperationsPrefix, StringComparison.Ordinal))
            return [];

        var names = description[DeletedOperationsPrefix.Length..];

        if (names.EndsWith('.'))
            names = names[..^1];

        return [.. names.Split(NamesSeparator, StringSplitOptions.RemoveEmptyEntries)];
    }

    private static string Truncate(string description) => description.Length <= Automation.ReviewDescriptionMaxLength
        ? description
        : description[..Automation.ReviewDescriptionMaxLength];
}
