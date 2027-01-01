using Senswave.Integration.Shared;

namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckResponse : BaseInternalResponse
{
    // One result for each check of the request, in the same order.
    public IList<OperationValueCheckResult> Results { get; init; } = [];
}
