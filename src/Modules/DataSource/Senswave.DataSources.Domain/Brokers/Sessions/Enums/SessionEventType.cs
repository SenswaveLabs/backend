namespace Senswave.DataSources.Domain.Brokers.Sessions.Enums;

public enum SessionEventType
{
    Empty = -1,

    Connected = 0,
    Disconnected = 1,
    Reconnecting = 2,
    FinishedByUser = 3,

    MessageReceived = 10,
    MessageIgnored = 11,
    MessagePublished = 12,
    FailedToPublishMessage = 13,
}
