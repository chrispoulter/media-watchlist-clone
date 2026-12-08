using System.Text.Encodings.Web;
using System.Text.Json;
using MediaWatchlist.Data.Users;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Infrastructure;
using Microsoft.AspNetCore.Identity;

namespace MediaWatchlist.Server.Features.Profile.DownloadPersonalData;

public class DownloadPersonalDataEndpoint : IEndpoint
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/profile/personal-data", HandleAsync)
            .RequireAuthorization()
            .Produces<PersonalDataResponse>(contentType: "application/json")
            .WithTags(Tags.Profile)
            .WithSummary("Download Personal Data")
            .WithDescription(
                "Download a copy of the personal data held for the current user as a JSON file. Passwords and two-factor secrets are not included."
            );
    }

    private static async Task<IResult> HandleAsync(
        CurrentUser currentUser,
        UserManager<User> userManager
    )
    {
        var user = await userManager.GetUserAsync(currentUser);

        if (user is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "User not found."
            );
        }

        var logins = await userManager.GetLoginsAsync(user);

        var response = new PersonalDataResponse(
            user.Id,
            user.Name,
            user.Email,
            user.EmailConfirmed,
            user.TwoFactorEnabled,
            logins.Select(l => l.LoginProvider)
        );

        return Results.File(
            JsonSerializer.SerializeToUtf8Bytes(response, JsonOptions),
            "application/json",
            "media-watchlist-data.json"
        );
    }
}
