namespace Senswave.Devices.Api.Operations.DisplayOperations;

public class DisplayOperationsResponse
{
    public IEnumerable<OperationDto> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}
