using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Application.Models;

public class RunLimitsModel
{
    public int CooldownSeconds { get; set; }

    public DateTime? CooldownEndsAtUtc { get; set; }

    public int RunsToday { get; set; }

    public int RunsPerDay { get; set; }

    public static RunLimitsModel ToDto(Automation automation, LimitsOptions limits, DateTime nowUtc) => new()
    {
        CooldownSeconds = limits.TriggerCooldownSeconds,
        CooldownEndsAtUtc = automation.RunState.CooldownEndsAtUtc(limits.TriggerCooldownSeconds),
        RunsToday = automation.RunState.Daily.CountOn(DateOnly.FromDateTime(nowUtc)),
        RunsPerDay = limits.RunsPerAutomationPerDay
    };
}
