using Microsoft.OpenApi.Models;

namespace Senswave.Devices.Api.Operations.Contracts.PostOperation;

public class PostOperationDto
{
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    public string Name { get; set; } = string.Empty;
    public bool IsJsonMatch { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string OperationConfiguration { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;
}