using MediaWatchlist.Data.Users;
using MediaWatchlist.Server.Common.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Rebus.Handlers;

namespace MediaWatchlist.Server.Features.Account.Register;

public class SendEmailConfirmationHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    IOptions<EmailSettings> emailSettings
) : IHandleMessages<SendEmailConfirmation>
{
    public const string Template =
        "MediaWatchlist.Server.Features.Account.Register.ConfirmEmail.html";

    public async Task Handle(SendEmailConfirmation message)
    {
        var user = await userManager.FindByIdAsync(message.UserId.ToString());

        if (user is null || user.EmailConfirmed)
        {
            return;
        }

        var code = await userManager.GenerateEmailConfirmationTokenAsync(user);

        var link = QueryHelpers.AddQueryString(
            $"{emailSettings.Value.SiteUrl}/confirm-email",
            new Dictionary<string, string?> { ["userId"] = user.Id.ToString(), ["code"] = code }
        );

        await emailService.SendTemplateEmailAsync(
            toAddress: user.Email!,
            subject: "Verify your email address | Media Watchlist",
            template: Template,
            model: new { user.Name, Link = link }
        );
    }
}
