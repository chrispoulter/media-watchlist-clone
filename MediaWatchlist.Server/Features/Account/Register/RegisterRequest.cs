using FluentValidation;
using MediaWatchlist.Data.Users;
using MediaWatchlist.Server.Common.Validation;

namespace MediaWatchlist.Server.Features.Account.Register;

public record RegisterRequest(string Name, string Email, string Password);

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().PlainEmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}
