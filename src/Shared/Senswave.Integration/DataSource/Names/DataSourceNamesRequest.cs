namespace Senswave.Integration.DataSource.Names;

public record DataSourceNamesRequest
{
    public List<Guid> DataSourceIds { get; set; } = [];
}
