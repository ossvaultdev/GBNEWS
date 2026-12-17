using System;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.DTOs;
using OmniAI.Core.Exceptions;
using OmniAI.Core.Interfaces;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel(IProjectWorkspaceService projectWorkspaceService)
    : ViewModelBase
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateProjectCommand))]
    private string projectName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateProjectCommand))]
    private bool isCreatingProject;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? createdProjectPath;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool HasCreatedProject => !string.IsNullOrWhiteSpace(CreatedProjectPath);

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    partial void OnCreatedProjectPathChanged(string? value) =>
        OnPropertyChanged(nameof(HasCreatedProject));

    private bool CanCreateProject() =>
        !IsCreatingProject && !string.IsNullOrWhiteSpace(ProjectName);

    [RelayCommand(CanExecute = nameof(CanCreateProject))]
    private async Task CreateProjectAsync()
    {
        IsCreatingProject = true;
        ErrorMessage = null;
        CreatedProjectPath = null;

        try
        {
            var project = await projectWorkspaceService.CreateProjectAsync(
                new CreateProjectRequest(ProjectName));
            CreatedProjectPath = project.RootPath;
            ProjectName = string.Empty;
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (ProjectWorkspaceException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de créer le dossier du projet : {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Accès au dossier de projets refusé : {exception.Message}";
        }
        finally
        {
            IsCreatingProject = false;
        }
    }
}
