using Senswave.DataSources.Api.Connection.Features.StartConnection;
using Senswave.DataSources.Application.Connection.Features.StartConnection;

namespace Senswave.DataSources.Api.Connection.Extensions;

internal static class ConnectionExtensions
{
    public static StartConnectionCommand ToCommand(this StartConnectionDto dto, Guid brokerId, Guid user) => new()
    {
        BrokerId = brokerId,
        UserId = user,
        Username = dto.Username,
        Password = dto.Password
    };
}
