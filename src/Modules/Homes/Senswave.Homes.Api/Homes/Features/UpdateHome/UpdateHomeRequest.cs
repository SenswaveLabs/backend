using System.Text.Json.Serialization;

namespace Senswave.Homes.Api.Homes.Features.UpdateHome;

public class UpdateHomeRequest
{
    private Guid? _dataSourceId;

    public Guid? DataSourceId
    {
        get => _dataSourceId;
        set
        {
            _dataSourceId = value;
            DataSourceIdSpecified = true;
        }
    }

    [JsonIgnore]
    public bool DataSourceIdSpecified { get; private set; }

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}
