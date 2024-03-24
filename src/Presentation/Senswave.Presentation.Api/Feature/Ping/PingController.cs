using MediatR;
using Microsoft.AspNetCore.Mvc;
using Senswave.Api.Feature.Ping.GetPing;
using Senswave.Shared.Extensions;

namespace Senswave.Api.Feature.Ping;

[ApiController]
[Route("api/[controller]")]
public class PingController(ISender sender)
{
    [HttpGet]

    public async Task<IResult> Get([FromQuery] string name = "Noname")
    {
        var query = new GetPingQuery()
        {
            Name = name
        };

        var result = await sender.Send(query);

        if (result.IsFailure)
            return ResultExtensions.ToResultsDetails(result);

        return Results.Ok(result.Data);
    }
}
