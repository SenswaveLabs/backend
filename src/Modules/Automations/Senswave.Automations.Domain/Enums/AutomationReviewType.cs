namespace Senswave.Automations.Domain.Enums;

/// <summary>
/// Why an automation needs the user's attention. Stored as text and sent to the app as a stable code.
/// </summary>
public enum AutomationReviewType
{
    None = 0,
    OperationDeleted = 1
}
