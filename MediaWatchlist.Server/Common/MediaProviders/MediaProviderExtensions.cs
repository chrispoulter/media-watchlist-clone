using MediaWatchlist.Server.Common.MediaProviders.Tmdb;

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
            case TmdbMediaProvider.ProviderName:
                builder.AddTmdbMediaProvider();
                break;

            default:
                throw new InvalidOperationException(
                    $"Unknown media provider '{mediaProviderSettings.Provider}'."
                );
        }

        return builder;
    }
}
