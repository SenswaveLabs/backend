namespace Senswave.Devices.Api.Operations.Features.DisplayOperation;

public class DisplayOperationResponse
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string OperationType { get; set; } = string.Empty;

    public string OperationConfiguration { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public DateTime ProcessedAtUtc { get; set; }
}