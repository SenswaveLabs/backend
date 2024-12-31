using Senswave.Abstractions.Queries;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Application.Homes.Features.Display;

public class DisplayHomeQuery : IQuery<DisplayHomeModel>
{
    public Guid UserId { get; set; }
    public Guid HomeId { get; set; }
}
