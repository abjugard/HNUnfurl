using io.bjugard.HNUnfurl.Clients;
using io.bjugard.HNUnfurl.Domain;

namespace io.bjugard.HNUnfurl.Services;

public class HackerNewsService(IHackerNewsApiClient client)
{
    public async Task<OpenGraphInfo> ParseItem(string id)
    {
        var itemResponse = await client.Get<HackerNewsItemResponse>(HackerNewsUrl.ItemUrl(UrlKind.Api, id));

        return OpenGraphInfo.From(itemResponse);
    }
}