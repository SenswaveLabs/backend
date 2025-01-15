namespace Senswave.Users.Api.Features.GetUser;

public class GetUserResponse
{
    public Guid Id { get; set; }

    public string Email { get; set; }

    public string Theme { get; set; }

    public string Language { get; set; }
}
