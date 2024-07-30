using Senswave.DataSources.Api.Brokers.Features.StartClient;
using Senswave.DataSources.Application.Brokers.Features.StartClient;

namespace Senswave.DataSources.Api.Brokers.Extensions;

internal static class ClientExtensions
{
    public static StartClientCommand ToCommand(this StartClientDto dto, Guid brokerId, Guid user) => new()
    {
        BrokerId = brokerId,
        UserId = user,
        Username = dto.Username,
        Password = dto.Password
    };
}
