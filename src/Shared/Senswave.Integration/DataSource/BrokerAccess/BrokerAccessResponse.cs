namespace Senswave.Integration.DataSource.BrokerAccess;

public class BrokerAccessResponse
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    public bool IsGranted { get; set; } = false;
}
