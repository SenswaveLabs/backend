using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity.Data;
using Refit;

namespace Senswave.Presentation.Seed.Users.Clients;

public interface IIdentityClient
{
    [Post("/auth/register")]
    Task Register(RegisterRequest request);

    [Post("/auth/login")]
    Task<AccessTokenResponse> Login(LoginRequest request);
}
