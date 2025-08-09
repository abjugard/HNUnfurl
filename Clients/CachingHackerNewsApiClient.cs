using Microsoft.Extensions.Caching.Memory;

namespace io.bjugard.HNUnfurl.Clients;

public class CachingHackerNewsApiClient(
        HackerNewsApiClient client,
        IMemoryCache memoryCache
    ) : IHackerNewsApiClient
{
    public Task<T> Get<T>(string uri)
    {
        return memoryCache.GetOrCreate(uri, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return client.Get<T>(uri);
        });
    }
}