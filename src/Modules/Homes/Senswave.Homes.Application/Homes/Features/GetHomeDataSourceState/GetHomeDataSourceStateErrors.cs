namespace Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

public static class GetHomeDataSourceStateErrors
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home not found in the database");
    public static Error HomeHasNoDataSource => Error.NotFound("HomeHasNoDataSource", "Home has no data source.");
}
