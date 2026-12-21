namespace Senswave.Automations.Domain.Runs;

/// <summary>
/// What happened to an automation after its trigger fired.
/// </summary>
public enum AutomationRunOutcome
{
    /// <summary>Conditions were met and the results were sent.</summary>
    Executed,

    /// <summary>The conditions were not met.</summary>
    NotExecuted,

    /// <summary>The automation is disabled or a run limit blocked it.</summary>
    Skipped,

    /// <summary>The trigger or a condition could not be evaluated.</summary>
    Failed
}
