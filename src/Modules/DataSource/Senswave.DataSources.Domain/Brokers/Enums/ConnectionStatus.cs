namespace Senswave.DataSources.Domain.Brokers.Enums;

public enum ConnectionStatus
{
    NotStarted = 0,
    Working = 1,
    Starting = 2,
    Restarting = 3,
    FailedToStart = 4
}
