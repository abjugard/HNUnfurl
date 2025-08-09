namespace io.bjugard.HNUnfurl.Domain;

public class OpenGraphInfo
{
    public static OpenGraphInfo From(HackerNewsItemResponse itemResponse) =>
        new()
        {
            Info =
            {
                { "Title", itemResponse.GetOgTitle() },
                { "Type", itemResponse.GetOgType() },
                { "Url", itemResponse.GetUrl() },
                { "Description", itemResponse.Text }
            }
        };

    public Dictionary<string, string> Info { get; } = new();

    public string Title => Info["Title"];
}