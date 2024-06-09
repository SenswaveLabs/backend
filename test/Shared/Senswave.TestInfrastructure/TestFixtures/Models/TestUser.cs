using Senswave.Users.Domain.ValueObjects;

namespace Senswave.TestInfrastructure.TestFixtures.Models;

public class TestUser
{
    public string Email { get; set; }
    public string Password { get; set; }
    public RoleTypes Role { get; set; }
}
