using MediaWatchlist.Data;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Infrastructure;
using MediaWatchlist.Server.Common.Validation;
using Microsoft.EntityFrameworkCore;

namespace MediaWatchlist.Server.Features.Watchlist.ReorderWatchlist;

public class ReorderWatchlistEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/watchlist/order", HandleAsync)
            .RequireAuthorization()
            .AddValidationFilter<ReorderWatchlistRequest>()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .WithTags(Tags.Watchlist)
            .WithSummary("Reorder Watchlist")
            .WithDescription(
                "Set the order of the current user's watchlist. Every item must be included exactly once."
            );
    }

    private static async Task<IResult> HandleAsync(
        ReorderWatchlistRequest request,
        CurrentUser currentUser,
        MediaWatchlistDbContext dbContext,
        ILogger<ReorderWatchlistEndpoint> logger,
        CancellationToken cancellationToken
    )
    {
        var items = await dbContext
            .WatchlistItems.Where(w => w.UserId == currentUser.Id)
            .ToDictionaryAsync(w => w.Id, cancellationToken);

        if (items.Count != request.Ids.Length || !request.Ids.All(items.ContainsKey))
        {
            logger.LogWarning(
                "Watchlist reorder ids mismatch: {RequestCount} given, {ItemCount} held",
                request.Ids.Length,
                items.Count
            );

            return Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    [nameof(request.Ids)] =
                    [
                        "Order must include every watchlist item exactly once.",
                    ],
                }
            );
        }

        for (var position = 0; position < request.Ids.Length; position++)
        {
            items[request.Ids[position]].Position = position;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Watchlist reordered with {Count} items", request.Ids.Length);

        return Results.NoContent();
    }
}
