namespace Senswave.Homes.Domain.Homes.Services;

public static class HomeDataSourceErrors
{
    public static Error NamesUnavailable => Error.ServerError("DataSourceNamesUnavailable", "Names of data sources could not be read.");
    public static Error StatesUnavailable => Error.ServerError("DataSourceStatesUnavailable", "States of data sources could not be read.");
}
