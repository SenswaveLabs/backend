using Senswave.Abstractions.Resulting;

namespace Senswave.Integration.Shared;

public record BaseInternalResponse
{
    public InternalRequestStatus StatusCode { get; set; } = InternalRequestStatus.Success;
    public Error Error { get; set; } = Error.None;

    public bool IsSuccess => StatusCode == InternalRequestStatus.Success;
    public bool IsFailure => StatusCode == InternalRequestStatus.Failure;
}