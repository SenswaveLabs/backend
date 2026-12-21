using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Application.Models;

public class HomeRunLimitsModel
{
    public int RunsToday { get; set; }

    public int RunsPerDay { get; set; }

    public static HomeRunLimitsModel ToDto(HomeReference? home, LimitsOptions limits, DateTime nowUtc) => new()
    {
        RunsToday = home?.DailyRuns.CountOn(DateOnly.FromDateTime(nowUtc)) ?? 0,
        RunsPerDay = limits.RunsPerHomePerDay
    };
}
