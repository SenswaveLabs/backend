namespace Senswave.Integration.Homes.HomeByDataSource;
/*
 * Message
 * Ask Homes which home uses the data source
 */
public record HomeByDataSourceRequest
{
    public Guid DataSourceId { get; init; }
}
