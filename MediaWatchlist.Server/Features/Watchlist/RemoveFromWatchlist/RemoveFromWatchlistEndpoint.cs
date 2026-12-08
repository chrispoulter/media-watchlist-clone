using MediaWatchlist.Data;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MediaWatchlist.Server.Features.Watchlist.RemoveFromWatchlist;

public class RemoveFromWatchlistEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/watchlist/{id:int}", HandleAsync)
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithTags(Tags.Watchlist)
            .WithSummary("Remove From Watchlist")
            .WithDescription("Remove an item from the current user's watchlist.");
    }

    private static async Task<IResult> HandleAsync(
        int id,
        CurrentUser currentUser,
        MediaWatchlistDbContext dbContext,
        ILogger<RemoveFromWatchlistEndpoint> logger,
        CancellationToken cancellationToken
    )
    {
        var deleted = await dbContext
            .WatchlistItems.Where(w => w.Id == id && w.UserId == currentUser.Id)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted == 0)
        {
            logger.LogWarning("Watchlist item {ItemId} not found", id);

            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Item not found in watchlist."
            );
        }

        logger.LogInformation("Watchlist item {ItemId} removed", id);

        return Results.NoContent();
    }
}
