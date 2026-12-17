namespace OmniAI.Core.Exceptions;

public sealed class ProjectWorkspaceException(string message, Exception innerException)
    : Exception(message, innerException);
