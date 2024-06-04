using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Connection.Features.StartConnection;

public class StartConnectionCommand : ICommand
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
