using System.Text.RegularExpressions;
using FluentValidation;

namespace MediaWatchlist.Server.Common.Validation;

public static partial class RuleBuilderExtensions
{
    public static IRuleBuilderOptions<T, string?> PlainEmailAddress<T>(
        this IRuleBuilder<T, string?> ruleBuilder
    ) =>
        ruleBuilder
            .Must(email => email is null || PlainEmailAddressRegex().IsMatch(email))
            .WithMessage("'{PropertyName}' is not a valid email address.");

    public static IRuleBuilderOptions<T, string?> HttpUrl<T>(
        this IRuleBuilder<T, string?> ruleBuilder
    ) =>
        ruleBuilder
            .Must(url => url is null || HttpUrlRegex().IsMatch(url))
            .WithMessage("'{PropertyName}' is not a valid URL.");

    [GeneratedRegex(
        @"^(?!\.)(?!.*\.\.)([A-Za-z0-9_'+\-\.]*)[A-Za-z0-9_+-]@([A-Za-z0-9][A-Za-z0-9\-]*\.)+[A-Za-z]{2,}\z",
        RegexOptions.CultureInvariant
    )]
    private static partial Regex PlainEmailAddressRegex();

    [GeneratedRegex(
        @"^https?://([A-Za-z0-9]([A-Za-z0-9\-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,}(:[0-9]{1,5})?([/?#][A-Za-z0-9\-._~:/?#\[\]@!$&'()*+,;=%]*)?\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    )]
    private static partial Regex HttpUrlRegex();
}
