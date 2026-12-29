namespace Senswave.Homes.Domain.Homes.Services;

public static class HomeDataSourceErrors
{
    public static Error NamesUnavailable => Error.ServerError("DataSourceNamesUnavailable", "Names of data sources could not be read.");
    public static Error StateUnavailable => Error.ServerError("DataSourceStateUnavailable", "State of the data source could not be read.");
}
