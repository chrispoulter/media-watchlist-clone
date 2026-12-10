using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Features.Watchlist;

public record WatchlistItemResponse(
    int Id,
    string ProviderId,
    MediaType MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate,
    DateTimeOffset AddedAt
);
