using FluentValidation;

namespace MediaWatchlist.Server.Features.Search;

public record SearchRequest(string? Query);

public class SearchRequestValidator : AbstractValidator<SearchRequest>
{
    public SearchRequestValidator()
    {
        RuleFor(x => x.Query).NotEmpty().MaximumLength(100);
    }
}
