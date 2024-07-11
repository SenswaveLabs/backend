namespace Senswave.Devices.Api.Operations.Contracts.GetOperations;

public class OperationListDto
{
    public IEnumerable<GetOperationDto> Items { get; set; } = [];
}
