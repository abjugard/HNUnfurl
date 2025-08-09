using io.bjugard.HNUnfurl.Clients;
using io.bjugard.HNUnfurl.Endpoints;
using io.bjugard.HNUnfurl.Services;

var builder = WebApplication.CreateSlimBuilder(args);

builder.WebHost.UseKestrelHttpsConfiguration();

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddLogging();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<DeviceDetectionService>();
builder.Services.AddSingleton<HackerNewsApiClient>();
builder.Services.AddSingleton<IHackerNewsApiClient, CachingHackerNewsApiClient>();
builder.Services.AddSingleton<HackerNewsService>();

var app = builder.Build();

app.MapHnEndpoints();

app.Run();
