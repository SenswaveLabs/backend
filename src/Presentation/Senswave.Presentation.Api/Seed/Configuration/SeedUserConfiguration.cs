using Senswave.Users.Domain.ValueObjects;

namespace Senswave.Api.Seed.Configuration;

public class SeedUserConfiguration
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public RoleTypes UserRole => Role switch
    {
        "admin" => RoleTypes.Admin,
        _ => RoleTypes.User
    };
    public string Role { get; set; }

    public SeedBrokerConfiguration Broker { get; set; }
}
