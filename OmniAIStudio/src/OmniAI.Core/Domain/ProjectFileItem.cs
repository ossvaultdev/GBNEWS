using OmniAI.Core.Localization;

namespace OmniAI.Core.Domain;

public sealed record ProjectFileItem(
    string Name,
    string FullPath,
    long SizeInBytes,
    DateTimeOffset LastModifiedUtc)
{
    /// <summary>The folder, the size and the date, for a list.</summary>
    public string Details => string.Join(
        " · ",
        Path.GetFileName(Path.GetDirectoryName(FullPath)),
        UiText.Size(SizeInBytes),
        LastModifiedUtc.ToLocalTime().ToString("g", UiText.Culture));
}
