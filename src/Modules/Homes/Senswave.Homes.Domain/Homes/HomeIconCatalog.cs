namespace Senswave.Homes.Domain.Homes;

public static class HomeIconCatalog
{
    public static IReadOnlyList<string> Keys { get; } = Array.AsReadOnly<string>(
    [
        "home-outline",
        "home",
        "business-outline",
        "building",
        "building-2",
        "factory",
        "warehouse",
        "castle",
        "hotel",
        "storefront-outline",
        "store",
        "location-outline",
        "map-pin",
        "pin-outline",
        "map-outline",
        "people-outline",
        "heart-outline",
        "leaf-outline",
        "trees",
        "sunny-outline",
        "sun",
        "globe-outline"
    ]);
}