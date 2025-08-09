using io.bjugard.HNUnfurl.Domain;

namespace io.bjugard.HNUnfurl.Endpoints;

public static class HnEndpoints
{
    public static void MapHnEndpoints(this WebApplication app)
    {
        app.MapHnItemEndpoint();

        app.MapGet("/{*_}", (HttpRequest request)
            => Results.Redirect(HackerNewsUrl.FrontendBaseUri
                                + request.Path
                                + request.QueryString));
    }
}