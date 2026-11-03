using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Operations.Features.DisplayOperations;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;

namespace Senswave.Devices.Api.Operations.DisplayOperations;

internal static class DisplayOperationsExtensions
{
    internal static DisplayOperationsResponse ToDisplayOperationResponse(this Result<DisplayOperationsModel> result) => new()
    {
        Items = [.. result.Data.Items.Select(o => o.ToDto())],
        Page = result.Data.Page,
        PageSize = result.Data.PageSize,
        TotalCount = result.Data.TotalCount
    };

    internal static OperationDto ToDto(this Operation operation) => new()
    {
        Id = operation.Id,
        Name = operation.Name,
        Type = operation.Type.FromOperationType()
    };
}
