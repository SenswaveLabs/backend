using Senswave.Abstractions.ValueObjects;

namespace Senswave.DataSource.Domain.Connections.ValueObjects;

public class BrokerCredentials : ValueObject
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
