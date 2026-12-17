namespace Senswave.Integration.Devices.Events;

public sealed record DeletedOperation
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
