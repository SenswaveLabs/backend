namespace Senswave.Integration.DataSource.States;

public record DataSourceStatesRequest
{
    public List<Guid> DataSourceReferenceIds { get; set; } = [];
}
