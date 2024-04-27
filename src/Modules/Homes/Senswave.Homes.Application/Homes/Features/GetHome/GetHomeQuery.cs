using Senswave.Abstractions.Queries;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeQuery : IQuery<Home>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
}