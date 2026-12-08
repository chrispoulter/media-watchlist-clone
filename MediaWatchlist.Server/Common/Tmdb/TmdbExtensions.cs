using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace MediaWatchlist.Server.Common.Tmdb;

public static class TmdbExtensions
{
    public static IHostApplicationBuilder AddTmdb(this IHostApplicationBuilder builder)
    {
        builder
            .Services.AddOptions<TmdbSettings>()
            .Bind(builder.Configuration.GetSection(TmdbSettings.SectionName))
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.ApiReadToken),
                $"{TmdbSettings.SectionName}:{nameof(TmdbSettings.ApiReadToken)} is required."
            );

        builder.Services.AddHttpClient<ITmdbClient, TmdbClient>(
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
