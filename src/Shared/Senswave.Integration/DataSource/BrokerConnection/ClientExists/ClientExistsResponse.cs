using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.BrokerConnection.ClientExists;

public record ClientExistsResponse : BaseInternalResponse
{
    public bool ClientExists { get; set; }
}
