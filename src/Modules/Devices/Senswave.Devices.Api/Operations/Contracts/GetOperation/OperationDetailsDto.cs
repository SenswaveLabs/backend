namespace Senswave.Devices.Api.Operations.Contracts.GetOperation;

public class OperationDetailsDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
    public string Topic { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public bool IsJsonMatch { get; set; }
    
    public string OperationType { get; set; } = string.Empty;
    
    public string OperationConfiguration { get; set; } = string.Empty;
    
    public string Value { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; }
}