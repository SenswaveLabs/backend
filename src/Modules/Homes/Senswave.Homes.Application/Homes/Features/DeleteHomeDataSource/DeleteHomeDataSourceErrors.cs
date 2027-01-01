namespace Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;

internal sealed class DeleteHomeDataSourceErrors
{
    public static Error HomeNotFound = Error.NotFound("HomeNotFound", "Home not found for user.");

    public static Error DataSourceNotFound = Error.NotFound("DataSourceNotFound", "Home has no data source.");

    public static Error FailedToCleanSubscribtionsForDataSource = Error.Conflict("FailedToCleanSubscribtionsForDataSource", "Failed to clean subscriptions for the data source.");
}
