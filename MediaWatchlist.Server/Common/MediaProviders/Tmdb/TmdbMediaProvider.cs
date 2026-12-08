using System.Globalization;
using System.Text.Json;
using MediaWatchlist.Data.WatchlistItems;
using Microsoft.Extensions.Options;

namespace MediaWatchlist.Server.Common.MediaProviders.Tmdb;

public class TmdbMediaProvider(
    HttpClient httpClient,
    IOptions<TmdbSettings> settings,
    ILogger<TmdbMediaProvider> logger
) : IMediaProvider
{
    public const string ProviderName = "tmdb";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public string Name => ProviderName;

    public async Task<IReadOnlyList<MediaSearchResult>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await httpClient.GetAsync(
            $"search/multi?query={Uri.EscapeDataString(query)}",
            cancellationToken
        );

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError(
                "TMDB search failed for {Query} with {StatusCode} {ReasonPhrase}",
                query,
                (int)response.StatusCode,
                response.ReasonPhrase
            );
        }

        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<TmdbSearchResponse>(
            JsonOptions,
            cancellationToken
        );

        return
        [
            .. (data?.Results ?? [])
                .Where(item => item.MediaType is "movie" or "tv")
                .Select(item => new MediaSearchResult(
                    $"{ProviderName}:{item.Id}",
                    item.MediaType == "movie" ? MediaType.Movie : MediaType.TvShow,
                    (item.Title ?? item.Name)!,
                    string.IsNullOrEmpty(item.PosterPath)
                        ? null
                        : new Uri(
                            settings.Value.ImageUrl,
                            item.PosterPath.TrimStart('/')
                        ).ToString(),
                    string.IsNullOrWhiteSpace(item.Overview) ? null : item.Overview,
                    ParseDate(item.ReleaseDate ?? item.FirstAirDate)
                )),
        ];
    }

    private static DateOnly? ParseDate(string? value) =>
        DateOnly.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date
        )
            ? date
            : null;

    private record TmdbSearchResponse(IReadOnlyList<TmdbSearchResult> Results);

    private record TmdbSearchResult(
        int Id,
        string MediaType,
        string? Title,
        string? Name,
        string? PosterPath,
        string? Overview,
        string? ReleaseDate,
        string? FirstAirDate
    );
}
