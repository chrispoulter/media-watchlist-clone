using FluentValidation;
using MediaWatchlist.Server.Common.Validation;

namespace MediaWatchlist.Server.Features.Account.Login;

public record LoginRequest(string Email, string Password, bool RememberMe);

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().PlainEmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}
