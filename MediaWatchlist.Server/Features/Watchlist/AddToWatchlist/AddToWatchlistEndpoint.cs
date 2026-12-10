using MediaWatchlist.Data;
using MediaWatchlist.Data.WatchlistItems;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Infrastructure;
using MediaWatchlist.Server.Common.Validation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MediaWatchlist.Server.Features.Watchlist.AddToWatchlist;

public class AddToWatchlistEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/watchlist", HandleAsync)
            .RequireAuthorization()
            .AddValidationFilter<AddToWatchlistRequest>()
            .Produces<WatchlistItemResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .WithTags(Tags.Watchlist)
            .WithSummary("Add To Watchlist")
            .WithDescription(
                $"Add an item to the end of the current user's watchlist, up to a limit of {WatchlistLimits.MaxItems} items."
            );
    }

    private static async Task<IResult> HandleAsync(
        AddToWatchlistRequest request,
        CurrentUser currentUser,
        MediaWatchlistDbContext dbContext,
        CancellationToken cancellationToken
    )
    {
        var count = await dbContext
            .WatchlistItems.Where(w => w.UserId == currentUser.Id)
            .CountAsync(cancellationToken);

        if (count >= WatchlistLimits.MaxItems)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: $"Watchlist limit of {WatchlistLimits.MaxItems} items reached."
            );
        }

        var maxPosition = await dbContext
            .WatchlistItems.Where(w => w.UserId == currentUser.Id)
            .MaxAsync(w => (int?)w.Position, cancellationToken);

        var item = new WatchlistItem
        {
            UserId = currentUser.Id,
            ProviderId = request.ProviderId,
            MediaType = request.MediaType!.Value,
            Title = request.Title,
            PosterUrl = request.PosterUrl,
            Overview = request.Overview,
            ReleaseDate = request.ReleaseDate,
            Position = (maxPosition ?? -1) + 1,
        };

        dbContext.WatchlistItems.Add(item);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException
                    is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }
            )
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Item already exists in watchlist."
            );
        }

        return Results.Created(
            $"/api/watchlist/{item.Id}",
            new WatchlistItemResponse(
                item.Id,
                item.ProviderId,
                item.MediaType,
                item.Title,
                item.PosterUrl,
                item.Overview,
                item.ReleaseDate,
                item.AddedAt
            )
        );
    }
}
