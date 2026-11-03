namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

public record GetHomesV2Response
{
    public IList<HomeV2Dto> Items { get; set; } = [];
}
