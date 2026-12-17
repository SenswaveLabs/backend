using Senswave.Homes.Domain.Homes;

namespace Senswave.Homes.Application.Homes.Features.GetHomeIcons;

public class GetHomeIconsHandler : IQueryHandler<GetHomeIconsQuery, IReadOnlyList<string>>
{
    public Task<Result<IReadOnlyList<string>>> Handle(GetHomeIconsQuery request, CancellationToken cancellationToken)
        => Task.FromResult(Result<IReadOnlyList<string>>.Success(HomeIconCatalog.Keys));
}
