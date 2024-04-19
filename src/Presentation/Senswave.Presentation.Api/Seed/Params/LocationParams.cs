namespace Senswave.Api.Seed.Params;

public class LocationParams
{
    public List<(string, string,string, Guid)> locationParams = new List<(string, string, string, Guid)>()
    {
        ("Poland", "Cracov", "Floriańska", Guid.Parse("550e8401-e29b-41d4-a716-446655440000")),
        ("Germany", "Berlin", "Alexanderplatz", Guid.Parse("550e8402-e29b-41d4-a716-446655440000")),
        ("USA", "New York", "Wall Street", Guid.Parse("550e8403-e29b-41d4-a716-446655440000"))
    };
}