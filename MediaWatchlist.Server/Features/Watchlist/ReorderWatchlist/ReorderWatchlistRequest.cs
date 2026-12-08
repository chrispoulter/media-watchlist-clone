using FluentValidation;

namespace MediaWatchlist.Server.Features.Watchlist.ReorderWatchlist;

public record ReorderWatchlistRequest(int[] Ids);

public class ReorderWatchlistRequestValidator : AbstractValidator<ReorderWatchlistRequest>
{
    public ReorderWatchlistRequestValidator()
    {
        RuleFor(x => x.Ids)
            .NotNull()
            .Must(ids => ids.Length <= WatchlistLimits.MaxItems)
            .WithMessage(
                $"'{{PropertyName}}' must not contain more than {WatchlistLimits.MaxItems} items."
            )
            .Must(ids => ids.Distinct().Count() == ids.Length)
            .WithMessage("'{PropertyName}' must not contain duplicates.");
    }
}
