using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Extensions;

public static class ClientEventTypeExtensions
{
    public static ClientEventType ToClientEventType(this string protocol) => protocol switch
    {
        "Connected" => ClientEventType.Connected,
        "Disconnected" => ClientEventType.Disconnected,
        "Reconnecting" => ClientEventType.Reconnecting,
        "FinishedByUser" => ClientEventType.FinishedByUser,
        "MessageIgnored" => ClientEventType.MessageIgnored,
        "MessagePublished" => ClientEventType.MessagePublished,
        "MessageReceived" => ClientEventType.MessageReceived,
        "FailedToPublishMessage" => ClientEventType.FailedToPublishMessage,
        _ => ClientEventType.Empty
    };

    public static string FromEventType(this ClientEventType protocol) => protocol switch
    {
        ClientEventType.Connected => "Connected",
        ClientEventType.Disconnected => "Disconnected",
        ClientEventType.Reconnecting => "Reconnecting",
        ClientEventType.FinishedByUser => "FinishedByUser",
        ClientEventType.MessageIgnored => "MessageIgnored",
        ClientEventType.MessagePublished => "MessagePublished",
        ClientEventType.MessageReceived => "MessageReceived",
        ClientEventType.FailedToPublishMessage => "FailedToPublishMessage",
        _ => "Empty",
    };
}
