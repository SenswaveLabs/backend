namespace Senswave.Homes.Api.Homes.Features.GetHomeDataSourceState;

public class GetHomeDataSourceStateResponse
{
    public string State { get; set; } = string.Empty;

    public ICollection<DataSourceStateDto> DataSources { get; set; } = [];
}
