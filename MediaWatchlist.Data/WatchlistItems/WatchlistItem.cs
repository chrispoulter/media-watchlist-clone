using MediaWatchlist.Data.Users;

namespace MediaWatchlist.Data.WatchlistItems;

public class WatchlistItem
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public string ProviderId { get; set; } = null!;

    public MediaType MediaType { get; set; }

    public string Title { get; set; } = null!;

    public string? PosterUrl { get; set; }

    public string? Overview { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public DateTimeOffset AddedAt { get; set; }

    public int Position { get; set; }
}
