namespace MediaWatchlist.Server.Common.Tmdb;

public interface ITmdbClient
{
    Task<IReadOnlyList<TmdbMedia>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default
    );
}
