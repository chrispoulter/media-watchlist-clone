using System.Linq.Expressions;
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
)
{
    public static Expression<Func<WatchlistItem, WatchlistItemResponse>> Projection { get; } =
        w => new WatchlistItemResponse(
            w.Id,
            w.ProviderId,
            w.MediaType,
            w.Title,
            w.PosterUrl,
            w.Overview,
            w.ReleaseDate,
            w.AddedAt
        );

    private static readonly Func<WatchlistItem, WatchlistItemResponse> CompiledProjection =
        Projection.Compile();

    public static WatchlistItemResponse From(WatchlistItem item) => CompiledProjection(item);
}
