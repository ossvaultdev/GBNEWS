using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IProjectWorkspaceService
{
    Task<IReadOnlyList<WorkspaceProject>> GetProjectsAsync(
        ICollection<string>? unreadableProjects = null,
        CancellationToken cancellationToken = default);

    Task<WorkspaceProject> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default);

    Task<WorkspaceProject> OpenProjectAsync(
        string projectPath,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectFileItem>> GetFilesAsync(
        WorkspaceProject project,
        string dataLakeFolder,
        CancellationToken cancellationToken = default);

    Task<DatasetImportResult> ImportDatasetAsync(
        WorkspaceProject project,
        DatasetImportOptions options,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
