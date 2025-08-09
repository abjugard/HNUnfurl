using io.bjugard.HNUnfurl.Domain;

namespace io.bjugard.HNUnfurl.Services;

public static class OpenGraphHtmlHelper
{
    private const int MaxMetaLength = 160;
    
    private const string OpenGraphHtmlStart =
        """
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8" />
        """;
    private const string OpenGraphHtmlEnd =
        """
        </head>
        </html>
        """;

    private const string OpenGraphHtml = 
        OpenGraphHtmlStart 
        + "  <title>{0}</title>\n"
        + "{1}\n" 
        + OpenGraphHtmlEnd;

    private static string[] MapMetas(Dictionary<string, string> info) =>
        info
            .Select(MapMeta)
            .ToArray();

    private static string MapMeta(KeyValuePair<string, string> x) 
        => $"""<meta property="og:{x.Key}" content="{ShortenString(x.Value)}" />""";

    private static string ShortenString(string input)
    {
        if (input == null) return string.Empty;
        return input.Length switch
        {
            <= MaxMetaLength => input,
            _ => $"{input.AsSpan(0, MaxMetaLength - 3).Trim()}..."
        };
    }

    public static string ToHtml(this OpenGraphInfo result)
        => string.Format(OpenGraphHtml, result.Title, string.Join("\n", MapMetas(result.Info)));
}