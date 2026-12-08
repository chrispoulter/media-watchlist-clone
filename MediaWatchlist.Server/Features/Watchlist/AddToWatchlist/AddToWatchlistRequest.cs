using FluentValidation;
using MediaWatchlist.Data.WatchlistItems;

namespace MediaWatchlist.Server.Features.Watchlist.AddToWatchlist;

public record AddToWatchlistRequest(
    string ProviderId,
    MediaType? MediaType,
    string Title,
    string? PosterUrl,
    string? Overview,
    DateOnly? ReleaseDate
);

public class AddToWatchlistRequestValidator : AbstractValidator<AddToWatchlistRequest>
{
    public AddToWatchlistRequestValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MediaType).NotNull().IsInEnum();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.PosterUrl)
            .MaximumLength(2048)
            .Must(url =>
                url is null
                || Uri.TryCreate(url, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            )
            .WithMessage("'{PropertyName}' must be a valid URL.");
        RuleFor(x => x.Overview).MaximumLength(5000);
    }
}
