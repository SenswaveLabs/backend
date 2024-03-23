namespace Senswave.Api.Feature.Ping.GetPing;

public class GetPingResponse
{
    public string Message { get; set; } = string.Empty;
    public DateTime Time { get; set; } = DateTime.Now;
}
