namespace Senswave.Devices.Domain.Devices.Options;

public class ValueHistoryOptions
{
    public int RetentionDays { get; set; } = 30;
    public int MinValuesPerOperation { get; set; } = 500;
    public int MaxValuesPerOperation { get; set; } = 10_000;
}
