namespace Senswave.Integration.DataSource.Names;

public record DataSourceNameItem
{
    public Guid DataSourceId { get; set; }
    public string Name { get; set; } = string.Empty;
}
