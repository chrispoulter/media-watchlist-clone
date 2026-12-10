using MediaWatchlist.Data;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MediaWatchlist.Server.Features.Watchlist.GetWatchlist;

public class GetWatchlistEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/watchlist", HandleAsync)
            .RequireAuthorization()
            .Produces<IEnumerable<WatchlistItemResponse>>()
            .WithTags(Tags.Watchlist)
            .WithSummary("Get Watchlist")
            .WithDescription("List the items in the current user's watchlist, in order.");
    }

    private static async Task<IResult> HandleAsync(
        CurrentUser currentUser,
        MediaWatchlistDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        var items = await dbContext
            .WatchlistItems.AsNoTracking()
            .Where(w => w.UserId == currentUser.Id)
            .OrderBy(w => w.Position)
            .ThenBy(w => w.Id)
            .Select(w => new WatchlistItemResponse(
                w.Id,
                w.ProviderId,
                w.MediaType,
                w.Title,
                w.PosterUrl,
                w.Overview,
                w.ReleaseDate,
                w.AddedAt
            ))
            .ToListAsync(cancellationToken);

        return Results.Ok(items);
    }
}
