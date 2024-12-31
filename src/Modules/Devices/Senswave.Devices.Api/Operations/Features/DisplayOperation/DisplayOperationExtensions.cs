using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Operations.Features.DisplayOperation;
using Senswave.Devices.Domain.Operations.Extensions;

namespace Senswave.Devices.Api.Operations.Features.DisplayOperation;

internal static class DisplayOperationExtensions
{
    internal static DisplayOperationResponse ToOperationResponse(this Result<ExtendedOperationModel> result)
    {

        var operation = result.Data.Operation;
        var topic = result.Data.Topic;

        var lastValue = operation.OperationValues.Any() ?
            operation.OperationValues.MaxBy(x => x.ProcessedAtUtc) : null;

        var operationDetails = new DisplayOperationResponse()
        {
            Id = operation.Id,
            Name = operation.Name,
            OperationConfiguration = operation.OperationConfiguration,
            OperationType = result.Data.Operation.OperationType.FromOperationType(),
            Topic = topic
        };

        if (lastValue != null)
        {
            operationDetails.Value = lastValue.Value;
            operationDetails.ProcessedAtUtc = lastValue.ProcessedAtUtc;
        }

        return operationDetails;
    }
}
