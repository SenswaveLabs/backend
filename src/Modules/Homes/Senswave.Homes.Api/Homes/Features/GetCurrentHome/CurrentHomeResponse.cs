namespace Senswave.Homes.Api.Homes.Features.GetCurrentHome;

public class CurrentHomeResponse
{
    public Guid Id { get; init; }

    public Guid? DataSourceId { get; init; }

    public string Name { get; init; }

    public string Icon { get; init; }
}