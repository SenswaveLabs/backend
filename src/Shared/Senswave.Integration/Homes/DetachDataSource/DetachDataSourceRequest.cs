namespace Senswave.Integration.Homes.DetachDataSource;

public record DetachDataSourceRequest
{
    public Guid DataSourceId { get; init; }
}
