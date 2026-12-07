using FluentValidation;
using MediaWatchlist.Server.Common.Validation;

namespace MediaWatchlist.Server.Features.Profile.ChangeEmail;

public record ChangeEmailRequest(string NewEmail);

public class ChangeEmailRequestValidator : AbstractValidator<ChangeEmailRequest>
{
    public ChangeEmailRequestValidator()
    {
        RuleFor(x => x.NewEmail).NotEmpty().PlainEmailAddress().MaximumLength(254);
    }
}
