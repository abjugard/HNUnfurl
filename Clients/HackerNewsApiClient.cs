using System.Text.Json;

namespace io.bjugard.HNUnfurl.Clients;

public class HackerNewsApiClient(IHttpClientFactory httpClientFactory, ILogger<HackerNewsApiClient> logger) : IHackerNewsApiClient
{
    public async Task<T> Get<T>(string uri)
    {
        var client = httpClientFactory.CreateClient();

        try
        {
            return await client.GetFromJsonAsync<T>(uri, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (Exception e)
        {
            logger.LogError($"Failed to fetch {uri}", e);
            throw;
        }
    }
}