namespace Senswave.Users.Api.Features.GetSettings;

public class GetUserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; }

    public string Theme { get; set; }
    public string Language { get; set; }
}
