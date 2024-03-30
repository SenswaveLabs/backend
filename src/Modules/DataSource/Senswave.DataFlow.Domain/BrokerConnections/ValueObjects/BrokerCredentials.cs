using Senswave.Abstractions.ValueObjects;

namespace Senswave.DataSources.Domain.BrokerConnections.ValueObjects;

public class BrokerCredentials : ValueObject
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
