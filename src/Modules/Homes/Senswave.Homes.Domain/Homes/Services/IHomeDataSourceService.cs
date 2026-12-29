namespace Senswave.Homes.Domain.Homes.Services;

public interface IHomeDataSourceService
{
    Task<Result<IReadOnlyDictionary<Guid, string>>> GetNames(IReadOnlyCollection<Guid> dataSourceIds, CancellationToken cancellationToken);
    Task<Result<IReadOnlyDictionary<Guid, string>>> GetStates(IReadOnlyCollection<Guid> dataSourceIds, CancellationToken cancellationToken);
}
