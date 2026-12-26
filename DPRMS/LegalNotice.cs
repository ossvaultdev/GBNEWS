namespace GBNews_PRJ1;

/// <summary>
/// The legal notice that must be accepted on the first use. Acceptance is stored in a
/// persistent cookie; the notice is shown again only if <see cref="Version"/> changes.
/// </summary>
public static class LegalNotice
{
    /// <summary>The version of the legal notice. Bump it when the terms change.</summary>
    public const string Version = "2026-12";

    /// <summary>The cookie that records the accepted version.</summary>
    public const string CookieName = "GBNews.Legal";
}
