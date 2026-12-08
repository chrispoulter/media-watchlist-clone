using MediaWatchlist.Server.Common.MediaProviders.Tmdb;

namespace MediaWatchlist.Server.Common.MediaProviders;

public class MediaProviderSettings
{
    public static string SectionName { get; } = "MediaProvider";

    public string Provider { get; set; } = TmdbMediaProvider.ProviderName;
}
