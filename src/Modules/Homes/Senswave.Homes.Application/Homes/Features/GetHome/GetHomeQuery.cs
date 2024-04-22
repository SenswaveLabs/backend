using Senswave.Abstractions.Queries;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQuery: IQuery<Home>
{
    public string UserId { get; set; } = string.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
}