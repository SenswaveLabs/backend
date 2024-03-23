using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Api.Feature.Ping.GetPing;

public class GetPingHandler : IResultHandler<GetPingQuery, GetPingResponse>
{
    public async Task<IResult<GetPingResponse>> Handle(GetPingQuery request, CancellationToken cancellationToken)
    {
        var response = new GetPingResponse
        {
            Message = $"Hello, {request.Name}!",
            Time = DateTime.Now
        };
        var result = Result<GetPingResponse>.Success(response);

        await Task.Delay(1000, cancellationToken);

        return result;
    }
}
