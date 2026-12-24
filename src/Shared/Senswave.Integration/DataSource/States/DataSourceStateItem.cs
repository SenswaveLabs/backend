namespace Senswave.Integration.DataSource.States;

public record DataSourceStateItem
{
    public Guid DataSourceReferenceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
}
