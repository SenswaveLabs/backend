namespace Senswave.Homes.Domain.Homes.Services;

public interface IHomeDataSourceService
{
    Task<Result<IReadOnlyDictionary<Guid, string>>> GetNames(IReadOnlyCollection<Guid> dataSourceIds, CancellationToken cancellationToken);
    Task<Result<string>> GetState(Guid dataSourceId, CancellationToken cancellationToken);
}
