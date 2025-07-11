using Microsoft.AspNetCore.SignalR;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using System.Text.Json.Nodes;

namespace Senswave.LiveUpdates.Api.Services.DataSourcesUpdates;

internal sealed class DataSourcesUpdateService(
    IHubContext<LiveUpdatesHub, ILiveUpdatesHub> context,
    ILogger<DataSourcesUpdateService> logger) : IDataSourcesUpdateService
{
    public Task UpdateDataSourceState(Guid dataSourceId, string state, CancellationToken cancellationToken)
    {
        var groupName = dataSourceId.ToDataSourcesGroupName();

        var message = new JsonObject()
        {
            ["dataSourceId"] = dataSourceId,
            ["state"] = state
        };


        logger.LogInformation("[DataSource: {dataSourceId}] Data source state update: {state}", dataSourceId, state);
        
        return context.Clients
            .Group(groupName)
            .Update("dataSourceStateUpdate", message);
    }
}
