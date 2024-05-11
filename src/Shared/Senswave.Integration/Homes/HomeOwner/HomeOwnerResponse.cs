
namespace Senswave.Integration.Homes.HomeOwner;

public record HomeOwnerResponse
{
    public bool HomeBelongsToOwner { get; set; }
    public Guid BrokerId { get; set; }
}