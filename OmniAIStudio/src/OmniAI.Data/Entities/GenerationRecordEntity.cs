namespace OmniAI.Data.Entities;

public sealed class GenerationRecordEntity
{
    public int Id { get; set; }

    public required string Engine { get; set; }

    public required string TaskType { get; set; }

    public string? ModelName { get; set; }

    public string? OutputRelativePath { get; set; }

    public string? Log { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
