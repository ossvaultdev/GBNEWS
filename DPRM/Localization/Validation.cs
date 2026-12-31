using GBNews_PRJ1.Localization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1;

/// <summary>The messages of the form checks. They are translated by <see cref="UiTextLocalizer"/>.</summary>
public static class Validation
{
    public const string Required = "Fill in the field: {0}.";
    public const string Length = "{0}: {1} characters at most.";
    public const string LengthBetween = "{0}: between {2} and {1} characters.";
    public const string Url = "{0}: enter a complete address, for example https://example.com/data.";
    public const string Email = "Enter a valid email address.";
    public const string Phone = "Enter a valid phone number.";
    public const string Invalid = "{0}: this value is not accepted.";
    public const string SamePassword = "The passwords do not match.";

    public static readonly string[] All = [Required, Length, LengthBetween, Url, Email, Phone, Invalid, SamePassword];
}

/// <summary>Gives the texts of <see cref="UiText"/> to the form labels and checks.</summary>
public sealed class UiTextLocalizer : IStringLocalizer
{
    public LocalizedString this[string name] => new(name, T(name));
    public LocalizedString this[string name, params object[] arguments] => new(name, F(name, arguments));
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
}

/// <summary>The account errors, in the language of the page.</summary>
public sealed class AccountErrors : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string text) => new() { Code = code, Description = text };

    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), T("This email address already has an account."));
    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), T("This email address already has an account."));
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), F("The password needs at least {0} characters.", length));
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), T("The password needs a number."));
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), T("The password needs a lowercase letter."));
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), T("The password needs an uppercase letter."));
}
