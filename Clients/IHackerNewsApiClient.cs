namespace io.bjugard.HNUnfurl.Clients;

public interface IHackerNewsApiClient
{
    Task<T> Get<T>(string uri);
}