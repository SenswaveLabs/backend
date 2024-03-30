using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Persistence;
using Senswave.DataSource.Domain;

namespace Senswave.DataSource.Application;

public class DataSourceDatabaseInitiializer(DataSourceContext dataSource, ILogger<DataSourceDatabaseInitiializer> logger) : IInitializer
{
    public Task Initialize()
    {
        return Task.CompletedTask;
    }
}
