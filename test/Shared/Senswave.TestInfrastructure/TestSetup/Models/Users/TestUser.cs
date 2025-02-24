using Senswave.Users.Domain.ValueObjects;

namespace Senswave.TestInfrastructure.TestSetup.Models.Users;

public class TestUser
{
    public string Email { get; set; }
    public string Password { get; set; }
    public RoleTypes Role { get; set; }
}
