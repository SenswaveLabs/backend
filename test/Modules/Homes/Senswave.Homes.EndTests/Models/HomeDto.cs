using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Models;

public class HomeDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("isOwner")]
    public bool IsOwner { get; set; }
}
