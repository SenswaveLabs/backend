namespace Senswave.Homes.Api.Homes.Features.GetHomes;

public record HomeListDto
{
    public IList<HomeListItemDto> Items { get; set; } = [];
}
