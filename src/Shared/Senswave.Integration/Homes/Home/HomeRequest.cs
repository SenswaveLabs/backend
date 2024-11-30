
namespace Senswave.Integration.Homes.Home;

public record HomeRequest
{
    public Guid UserId { get; set; }
    public Guid HomeId { get; set; }
}
