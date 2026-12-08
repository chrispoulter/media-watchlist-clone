namespace MediaWatchlist.Server.Common.MediaProviders.Providers;

public interface IMediaProvider
{
    /// <summary>
    /// Prefixes the provider ID of every title saved from this provider, such as <c>tmdb:603</c>,
    /// so it must never change once items have been saved.
    /// </summary>
    string Source { get; }

    Task<IReadOnlyList<ProviderMedia>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default
    );
}
