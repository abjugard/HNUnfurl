namespace io.bjugard.HNUnfurl.Domain;

public record HackerNewsItemResponse
{
    public int Id { get; init; }
    public bool Deleted { get; init; }
    public string Type { get; init; }
    public string By { get; init; }
    public long Time { get; init; }
    public string Text { get; init; }
    public bool Dead { get; init; }
    public int? Parent { get; init; }
    public int? Poll { get; init; }
    public IEnumerable<int> Kids { get; init; }
    public string Url { get; init; }
    public int Score { get; init; }
    public string Title { get; init; }
    public IEnumerable<int> Parts { get; init; }
    public int Descendants { get; init; }
    
    public DateTime DateTime => DateTimeOffset.FromUnixTimeSeconds(Time).UtcDateTime;

    public string GetOgTitle() =>
        Type switch
        {
            "comment" => $"Comment by {By} @ {DateTime:u}",
            _ => Title,
        };

    public string GetOgType() =>
        Type switch
        {
            "comment" => "article",
            _ => "website",
        };

    public string GetUrl() => HackerNewsUrl.ItemUrl(UrlKind.Frontend, Id);
}