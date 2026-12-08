using System.Net.Http.Headers;
using MediaWatchlist.Server.Common.MediaProviders.Providers;
using MediaWatchlist.Server.Common.MediaProviders.Providers.Tmdb;
using Microsoft.Extensions.Options;

namespace MediaWatchlist.Server.Common.MediaProviders;

public static class MediaProviderExtensions
{
    public static IHostApplicationBuilder AddMediaProvider(this IHostApplicationBuilder builder)
    {
        var mediaProviderSettings = builder
            .Configuration.GetSection(MediaProviderSettings.SectionName)
            .Get<MediaProviderSettings>()
            ?? new MediaProviderSettings();

        switch (mediaProviderSettings.Provider)
        {
            case "Tmdb":
                builder
                    .Services.AddOptions<TmdbSettings>()
                    .Bind(builder.Configuration.GetSection(TmdbSettings.SectionName));
                builder.Services.AddHttpClient(
                    TmdbMediaProvider.HttpClientName,
                    (serviceProvider, httpClient) =>
                    {
                        var settings = serviceProvider
                            .GetRequiredService<IOptions<TmdbSettings>>()
                            .Value;

                        httpClient.BaseAddress = settings.ApiUrl;
                        httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", settings.ApiReadToken);
                    }
                );
                builder.Services.AddSingleton<IMediaProvider, TmdbMediaProvider>();
                break;

            default:
                throw new InvalidOperationException(
                    $"Unknown media provider '{mediaProviderSettings.Provider}'."
                );
        }

        return builder;
    }
}
