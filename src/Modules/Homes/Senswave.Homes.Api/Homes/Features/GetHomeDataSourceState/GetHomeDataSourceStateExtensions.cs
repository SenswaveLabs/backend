using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.GetHomeDataSourceState;

public static class GetHomeDataSourceStateExtensions
{
    private const string WorkingState = "Working";

    private const string UnknownState = "Empty";

    private static readonly string[] StatesFromTheWorst = ["Stopped", "NotStarted", "Restarting"];

    public static GetHomeDataSourceStateResponse ToStateResponse(this Result<List<DataSourceModel>> result) => new()
    {
        State = result.Data.Select(x => x.State).ToList().ToGeneralState(),
        DataSources = [.. result.Data.Select(x => new DataSourceStateDto { Id = x.Id, State = x.State })]
    };

    public static string ToGeneralState(this IReadOnlyCollection<string> states)
    {
        var worstState = StatesFromTheWorst.FirstOrDefault(states.Contains);

        if (worstState is not null)
            return worstState;

        return states.Count > 0 && states.All(x => x == WorkingState) ? WorkingState : UnknownState;
    }
}
