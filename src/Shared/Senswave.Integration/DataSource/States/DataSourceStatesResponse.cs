using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.States;

public record DataSourceStatesResponse : BaseInternalResponse
{
    public List<DataSourceStateItem> DataSources { get; set; } = [];
}
