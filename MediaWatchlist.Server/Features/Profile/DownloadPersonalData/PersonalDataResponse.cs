using MediaWatchlist.Server.Features.Watchlist;

namespace MediaWatchlist.Server.Features.Profile.DownloadPersonalData;

public record PersonalDataResponse(
    Guid Id,
    string? Name,
    string? Email,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    IEnumerable<string> LinkedAccounts,
    IEnumerable<WatchlistItemResponse> Watchlist
);
