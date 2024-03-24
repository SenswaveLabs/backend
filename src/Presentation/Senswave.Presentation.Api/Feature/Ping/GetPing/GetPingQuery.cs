using MediatR;
using Senswave.Abstractions.Queries;
using Senswave.Abstractions.Resulting;

namespace Senswave.Api.Feature.Ping.GetPing;

public class GetPingQuery : IQuery<GetPingResponse>
{
    public string Name { get; set; } = string.Empty;
}
