namespace Senswave.Integration.Devices.UnlinkDataPoints;

public record UnlinkDataPointsRequest
{
    public IReadOnlyCollection<Guid> DataPointIds { get; init; } = [];
}
