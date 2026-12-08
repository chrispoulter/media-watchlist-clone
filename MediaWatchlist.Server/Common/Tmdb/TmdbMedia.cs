using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Common.Tmdb;

public record TmdbMedia(
    string ProviderId,
    MediaType MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate
);
