using MediaWatchlist.Server.Common.Caching;
using MediaWatchlist.Server.Common.Infrastructure;
using MediaWatchlist.Server.Common.Tmdb;
using MediaWatchlist.Server.Common.Validation;

namespace MediaWatchlist.Server.Features.Search;

public class SearchEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/search", HandleAsync)
            .RequireAuthorization()
            .RequireRateLimiting(RateLimitPolicies.Search)
            .AddValidationFilter<SearchRequest>()
            .Produces<IEnumerable<SearchResultResponse>>()
            .WithTags(Tags.Search)
            .WithSummary("Search")
            .WithDescription("Search TMDB for movies and TV shows.");
    }

    private static async Task<IResult> HandleAsync(
        [AsParameters] SearchRequest request,
        ITmdbClient tmdbClient,
        ICacheService cacheService,
        CancellationToken cancellationToken
    )
    {
        var query = request.Query!.Trim().ToLowerInvariant();

        var results = await cacheService.GetOrCreateAsync(
            $"search:tmdb:{query}",
            async token => await tmdbClient.SearchAsync(query, token),
            policyName: CachePolicies.Search,
            cancellationToken: cancellationToken
        );

        return Results.Ok(
            results.Select(item => new SearchResultResponse(
                item.ProviderId,
                item.MediaType,
                item.Title,
                item.PosterUrl,
                item.Overview,
                item.ReleaseDate
            ))
        );
    }
}
