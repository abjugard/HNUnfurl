namespace io.bjugard.HNUnfurl.Domain;

public static class HackerNewsUrl
{
    private const string ApiBaseUri = "https://hacker-news.firebaseio.com/v0";
    private const string ItemApiEndpoint = ApiBaseUri + "/item/{0}.json";

    public const string FrontendBaseUri = "https://news.ycombinator.com";
    private const string ItemFrontendPath = FrontendBaseUri + "/item?id={0}";
    
    public static string ItemUrl(UrlKind kind, object id) =>
        kind switch
        {
            UrlKind.Api => string.Format(ItemApiEndpoint, id),
            UrlKind.Frontend => string.Format(ItemFrontendPath, id),
            _ => throw new NotImplementedException()
        };
}