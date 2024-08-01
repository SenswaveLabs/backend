using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Extensions;

public static class ClientEventTypeExtensions
{
    public static ClientEventType ToClientEventType(this string protocol) => protocol switch
    {
        "Connected" => ClientEventType.Connected,
        "Disconnected" => ClientEventType.Disconnected,
        "Information" => ClientEventType.Information,
        "Warning" => ClientEventType.Warning,
        _ => ClientEventType.Error
    };

    public static string FromProtocol(this ClientEventType protocol) => protocol switch
    {
        ClientEventType.Connected => "Connected",
        ClientEventType.Disconnected => "Disconnected",
        ClientEventType.Information => "Information",
        ClientEventType.Warning => "Warning",
        _ => "Error",
    };
}
