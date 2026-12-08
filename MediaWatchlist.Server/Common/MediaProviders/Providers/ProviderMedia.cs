using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Common.MediaProviders.Providers;

public record ProviderMedia(
    string ExternalId,
    MediaType MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate
);
