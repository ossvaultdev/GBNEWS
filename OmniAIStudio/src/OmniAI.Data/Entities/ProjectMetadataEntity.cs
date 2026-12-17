namespace OmniAI.Data.Entities;

public sealed class ProjectMetadataEntity
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string ProjectId { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
