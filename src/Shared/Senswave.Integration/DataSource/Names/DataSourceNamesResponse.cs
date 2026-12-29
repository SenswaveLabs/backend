using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.Names;

public record DataSourceNamesResponse : BaseInternalResponse
{
    public List<DataSourceNameItem> DataSources { get; set; } = [];
}
