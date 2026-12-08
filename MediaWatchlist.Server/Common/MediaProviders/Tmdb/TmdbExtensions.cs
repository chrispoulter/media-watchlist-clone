using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace MediaWatchlist.Server.Common.MediaProviders.Tmdb;

public static class TmdbExtensions
{
    public static IHostApplicationBuilder AddTmdbMediaProvider(this IHostApplicationBuilder builder)
    {
        builder
            .Services.AddOptions<TmdbSettings>()
            .Bind(builder.Configuration.GetSection(TmdbSettings.SectionName));

        builder.Services.AddHttpClient<IMediaProvider, TmdbMediaProvider>(
            (serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<TmdbSettings>>().Value;

                httpClient.BaseAddress = settings.ApiUrl;
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "Bearer",
                    settings.ApiReadToken
                );
            }
        );

        return builder;
    }
}
