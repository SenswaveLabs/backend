using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

public class PutBrokerCredentialsCommand : ICommand
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string OwnerId { get; set; }
    public string BrokerId { get; set; }
}
