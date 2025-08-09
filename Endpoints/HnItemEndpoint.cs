using System.Net.Mime;
using io.bjugard.HNUnfurl.Domain;
using io.bjugard.HNUnfurl.Services;
using Microsoft.AspNetCore.Mvc;

namespace io.bjugard.HNUnfurl.Endpoints;

public static class HnItemEndpoint
{
    public static void MapHnItemEndpoint(this WebApplication app) =>
        app.MapGet("/item", async (
            [AsParameters] HnItemRequest request,
            DeviceDetectionService dds,
            HackerNewsService hnService) =>
        {
            if (!dds.IsBot())
            {
                return Results.Redirect(
                    HackerNewsUrl.ItemUrl(UrlKind.Frontend, request.Id));
            }

            var result = await hnService.ParseItem(request.Id);
            
            return Results.Text(result.ToHtml(), MediaTypeNames.Text.Html);
        });
}

public record HnItemRequest([FromQuery] string Id);