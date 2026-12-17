namespace OmniAI.Core.Domain;

public sealed record WorkspaceProject(
    Guid Id,
    string Name,
    string RootPath,
    DateTimeOffset CreatedAtUtc,
    ProjectDataLake DataLake);

public sealed record ProjectDataLake(
    string RawModelsPath,
    string DatasetsPath,
    string CheckpointsPath,
    string OutputsPath);
