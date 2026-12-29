using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.DataSource.Names;
using Senswave.Integration.DataSource.States;

namespace Senswave.Homes.Infrastructure.Homes.Services;

internal sealed class HomeDataSourceService(
    IRequestClient<DataSourceNamesRequest> namesClient,
    IRequestClient<DataSourceStatesRequest> statesClient,
    TimeProvider timeProvider,
    ILogger<HomeDataSourceService> logger) : IHomeDataSourceService
{
    private static readonly TimeSpan NamesTimeout = TimeSpan.FromSeconds(5);

    private static readonly TimeSpan StatesTimeout = TimeSpan.FromSeconds(25);

    public async Task<Result<IReadOnlyDictionary<Guid, string>>> GetNames(IReadOnlyCollection<Guid> dataSourceIds, CancellationToken cancellationToken)
    {
        if (dataSourceIds.Count == 0)
            return Result<IReadOnlyDictionary<Guid, string>>.Success(new Dictionary<Guid, string>());

        using var timeout = new CancellationTokenSource(NamesTimeout, timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);

        try
        {
            var response = await namesClient.GetResponse<DataSourceNamesResponse>(
                new DataSourceNamesRequest { DataSourceIds = [.. dataSourceIds] },
                linked.Token);

            return Result<IReadOnlyDictionary<Guid, string>>.Success(
                response.Message.DataSources.ToDictionary(x => x.DataSourceId, x => x.Name));
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "[Count: {Count}] Failed to read names of data sources.", dataSourceIds.Count);
            return Result<IReadOnlyDictionary<Guid, string>>.Failure(HomeDataSourceErrors.NamesUnavailable);
        }
    }

    public async Task<Result<IReadOnlyDictionary<Guid, string>>> GetStates(IReadOnlyCollection<Guid> dataSourceIds, CancellationToken cancellationToken)
    {
        if (dataSourceIds.Count == 0)
            return Result<IReadOnlyDictionary<Guid, string>>.Success(new Dictionary<Guid, string>());

        using var timeout = new CancellationTokenSource(StatesTimeout, timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);

        try
        {
            var response = await statesClient.GetResponse<DataSourceStatesResponse>(
                new DataSourceStatesRequest { DataSourceReferenceIds = [.. dataSourceIds] },
                linked.Token);

            return Result<IReadOnlyDictionary<Guid, string>>.Success(
                response.Message.DataSources.ToDictionary(x => x.DataSourceReferenceId, x => x.State));
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "[Count: {Count}] Failed to read states of data sources.", dataSourceIds.Count);
            return Result<IReadOnlyDictionary<Guid, string>>.Failure(HomeDataSourceErrors.StatesUnavailable);
        }
    }
}
