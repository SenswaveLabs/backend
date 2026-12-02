using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperations;

public class DisplayOperationsModel
{
    public IReadOnlyCollection<Operation> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}
