using System.Text.Json;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Microsoft.Extensions.Caching.Distributed;
#pragma warning restore IDE0130 // Namespace does not match folder structure

public static class DistributedCacheExtensions
{
    public static async Task<T?> GetValueTypeAsync<T>(this IDistributedCache distributedCache, string key, CancellationToken cancellationToken = default)
        where T : struct
    {
        try
        {
            var result = await distributedCache.GetStringAsync(key, cancellationToken);
            return result != null ? JsonSerializer.Deserialize<T>(result) : null;
        }
        catch
        {
            return null;
        }
    }

    public static async Task<T?> GetReferenceTypeAsync<T>(this IDistributedCache distributedCache, string key, CancellationToken cancellationToken = default)
        where T : class
    {
        try
        {
            var result = await distributedCache.GetStringAsync(key, cancellationToken);
            return result != null ? JsonSerializer.Deserialize<T>(result) : null;
        }
        catch
        {
            return null;
        }
    }

    public static async Task RemoveAsync(this IDistributedCache distributedCache, string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await distributedCache.RemoveAsync(key, cancellationToken);
        }
        catch { }
    }

    public static async Task SetAsync<T>(this IDistributedCache distributedCache, string key, T value, TimeSpan duration, CancellationToken cancellationToken = default)
        where T : notnull
    {
        try
        {
            var serializedValue = JsonSerializer.Serialize(value);

            var options = new DistributedCacheEntryOptions()
                .SetAbsoluteExpiration(duration);

            await distributedCache.SetStringAsync(key, serializedValue, options, cancellationToken);
        }
        catch { }
    }
}

public static class ReferenceTypeDistributedCacheWrapperExtensions
{
    public static async Task<T?> GetAsync<T>(this IDistributedCache distributedCache, string key, CancellationToken cancellationToken = default)
        where T : class
        => await distributedCache.GetReferenceTypeAsync<T>(key, cancellationToken);
}

public static class ValueTypeDistributedCacheWrapperExtensions
{
    public static async Task<T?> GetAsync<T>(this IDistributedCache distributedCache, string key, CancellationToken cancellationToken = default)
        where T : struct
        => await distributedCache.GetValueTypeAsync<T>(key, cancellationToken);
}
