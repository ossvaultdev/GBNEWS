using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IProjectWorkspaceService
{
    Task<WorkspaceProject> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default);
}
