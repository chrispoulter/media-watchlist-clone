namespace MediaWatchlist.Server.Common.MediaProviders;

public interface IMediaProvider
{
    string Name { get; }

    Task<IReadOnlyList<MediaSearchResult>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default
    );
}
