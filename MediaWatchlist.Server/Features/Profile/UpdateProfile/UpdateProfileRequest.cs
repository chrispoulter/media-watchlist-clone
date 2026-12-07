using FluentValidation;
using MediaWatchlist.Data.Users;

namespace MediaWatchlist.Server.Features.Profile.UpdateProfile;

public record UpdateProfileRequest(string Name);

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}
