using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Common.MediaProviders;

public record MediaSearchResult(
    string ProviderId,
    MediaType MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate
);
