using Microsoft.AspNetCore.Mvc;
using Senswave.Users.Application.Auth.Google;

namespace Senswave.Users.Api.Auth.Google;

public class GoogleAuthEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/login/google", Login)
            .WithTags(UsersModule.AuthorizationTag)
            .WithGroupName(UsersModule.GroupName);
    }

    private async Task<IResult> Login(
        IMediator mediator,
        [FromBody] GoogleAuthRequest request)
    {
        var command = new GoogleAuthCommand
        {
            Code = request.Code
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return TypedResults.Empty;
    }
}
