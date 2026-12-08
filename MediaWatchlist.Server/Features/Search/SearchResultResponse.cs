using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Features.Search;

public record SearchResultResponse(
    string ProviderId,
    MediaType MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate,
    int? WatchlistItemId
);
