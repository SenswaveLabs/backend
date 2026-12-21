namespace Senswave.Automations.Domain.Options;

public class LimitsOptions
{
    public const string SectionName = $"{AutomationOptions.SectionName}:Limits";

    public int AutomationsPerHome { get; set; } = 16;

    public int TriggerCooldownSeconds { get; set; } = 30;

    public int RunsPerAutomationPerDay { get; set; } = 20;

    public int RunsPerHomePerDay { get; set; } = 100;
}
