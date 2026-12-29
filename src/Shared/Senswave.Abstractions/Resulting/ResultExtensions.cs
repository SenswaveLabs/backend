namespace Senswave.Abstractions.Resulting;

public static class ResultExtensions
{
    public static TValue GetValueOrDefault<TKey, TValue>(this Result<IReadOnlyDictionary<TKey, TValue>> result, TKey key, TValue defaultValue)
        => result.IsSuccess && result.Data.TryGetValue(key, out var value) ? value : defaultValue;
}
