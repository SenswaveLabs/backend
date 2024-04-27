using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

public class PutBrokerCredentialsCommand : ICommand
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}
