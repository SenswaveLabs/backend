namespace Senswave.Automations.Domain;

/// <summary>
/// Size limits for values stored in automation conditions and results.
/// They match the limits of the device operations the values are sent to.
/// </summary>
public static class AutomationValueLimits
{
    /// <summary>Longest text a value may hold, as for Text operations.</summary>
    public const int MaxTextLength = 2048;

    /// <summary>Longest option value, as for Options operations.</summary>
    public const int MaxOptionLength = 64;

    /// <summary>Most options one condition may list, as an Options operation holds at most 10.</summary>
    public const int MaxOptions = 10;
}
