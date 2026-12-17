namespace OmniAI.Data.Entities;

public sealed class ModelAssetEntity
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Family { get; set; }

    public required string RelativePath { get; set; }

    public string? Sha256 { get; set; }

    public DateTimeOffset AddedAtUtc { get; set; }
}
