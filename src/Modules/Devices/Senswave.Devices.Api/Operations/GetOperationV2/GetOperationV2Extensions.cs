using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;

namespace Senswave.Devices.Api.Operations.GetOperationV2;

internal static class GetOperationV2Extensions
{
    internal static GetOperationV2Response ToOperationV2Response(this Result<Operation> result) => new()
    {
        Id = result.Data.Id,
        Name = result.Data.Name,
        Configuration = result.Data.Configuration,
        Type = result.Data.Type.FromOperationType(),
        DataPointId = result.Data.DataPointId
    };
}
