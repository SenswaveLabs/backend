using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Senswave.Api.Feature.Ping.GetPing;
using Senswave.Shared.Extensions;

namespace Senswave.Api.Feature.Ping;

[ApiController]
[Route("api/ping")]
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
            return result.ToResultsDetails();

        return Results.Ok(result.Data);
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    [Route("auth")]
    public IResult PingAuthorized()
    {
        return Results.Ok("Pong");
    }
}
