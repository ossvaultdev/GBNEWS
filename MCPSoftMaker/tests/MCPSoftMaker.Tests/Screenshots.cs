using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MCPSoftMaker.Controls;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;
using MCPSoftMaker.ViewModels;
using MCPSoftMaker.Views;

namespace MCPSoftMaker.Tests;

/// <summary>
/// Draws the images of the documentation again. It does nothing in a usual run of the tests: set SOFTMAKER_IMAGES to
/// the folder of the images (the first page in each language goes to the folders beside it), and SOFTMAKER_WORK to an empty folder with a short path, which is visible on them.
/// </summary>
public class Screenshots
{
    [Fact]
    public async Task Draw()
    {
        if (Environment.GetEnvironmentVariable("SOFTMAKER_IMAGES") is not { Length: > 0 } images || Environment.GetEnvironmentVariable("SOFTMAKER_WORK") is not { Length: > 0 } work) return;
        Directory.CreateDirectory(images);
        await InterfaceTests.Session.Dispatch(async () =>
        {
            using var store = new MetadataStore(Path.Combine(work, "metadata.db"));
            var design = new DesignService(store);
            var packages = new PackageService(design, new ProjectService(design));
            var projects = Path.Combine(work, "Projects");
            foreach (var name in new[] { "NotesSite", "ContactsApi", "PointOfSale", "ResearchTeam", "LocalChat", "DeliveryTracker" })
            {
                await packages.ImportAsync(Path.Combine(PackageService.ExamplesFolder, name), projects, "", name is "NotesSite" or "ContactsApi" ? "WEB" : "GROUP 01");
            }
            var model = new MainViewModel(store, []);
            var window = new MainWindow { DataContext = model, Width = 1600, Height = 900 };
            window.Show();

            var creation = (NewProjectViewModel)model.Page!;
            (creation.Name, creation.Description, creation.ParentFolder) = ("CustomerManager", "Customers, their orders and their invoices", projects);
            Save("new-project");

            model.ShowExamplesCommand.Execute(null);
            var examples = (ExamplesViewModel)model.Page!;
            examples.Selected = examples.Items.First(e => e.Name == "PointOfSale");
            examples.ParentFolder = projects;
            Save("examples");

            var shop = Open("PointOfSale");
            shop.Select(store.Controls(store.Screens(shop.Project.Id)[0].Id).First(c => c.Name == "BasketGrid"), Stage.Design);
            Save("design");
            foreach (var language in Translator.Languages.Skip(1))
            {
                model.Language = language;
                Directory.CreateDirectory(Path.Combine(images, "..", language.Code));
                Save(Path.Combine("..", language.Code, "design"));
            }
            model.Language = Translator.Languages[0];
            shop.Stage = Stage.Links;
            Save("links");
            shop.Select(store.Functions(shop.Project.Id).First(f => f.Name == "Checkout"), Stage.Functions);
            Save("functions");
            shop.Stage = Stage.Data;
            Save("data");
            shop.Stage = Stage.Tools;
            Save("claude-tools");
            shop.Stage = Stage.Claude;
            shop.Prompt = "Write the sale: a bar code adds the item to the basket, and Checkout prints the receipt.";
            Save("claude-code");
            Open("LocalChat").Stage = Stage.Models;
            Save("models");
            var team = Open("ResearchTeam");
            team.Select(store.Models(team.Project.Id)[0], Stage.Agents);
            Save("agents");
            var phone = Open("DeliveryTracker");
            phone.Select(store.Screens(phone.Project.Id)[2], Stage.Design);
            Save("mobile");

            var contacts = Open("ContactsApi");
            contacts.Stage = Stage.Run;
            contacts.ReleaseNotes = "Search by name and by e-mail";
            await contacts.TestCommand.ExecuteAsync(null);
            Assert.False(contacts.HasFailed, contacts.RunOutput);
            Save("run");
            await contacts.FinishCommand.ExecuteAsync(null);
            Assert.False(contacts.HasFailed, contacts.RunOutput);
            var notes = Open("NotesSite");
            notes.Stage = Stage.Run;
            notes.ReleaseNotes = "Write, search and change notes";
            await notes.FinishCommand.ExecuteAsync(null);
            Assert.False(notes.HasFailed, notes.RunOutput);

            model.ShowApplicationsCommand.Execute(null);
            var apps = (ApplicationsViewModel)model.Page!;
            apps.Selected = apps.Items.Single(a => a.Project.Name == "ContactsApi");
            apps.LaunchCommand.Execute(null);
            for (var i = 0; i < 60 && apps.Address is null; i++) await Task.Delay(500);
            await Task.Delay(500);
            Save("applications");
            model.Close();

            model.ShowProjectsCommand.Execute(null);
            var list = (ProjectsViewModel)model.Page!;
            list.Selected = list.Rows.First(r => r.Project.Name == "PointOfSale");
            Save("projects");
            window.Close();
            return true;

            WorkspaceViewModel Open(string name)
            {
                model.SelectedProject = model.Projects.Single(p => p.Title == name);
                return (WorkspaceViewModel)model.Page!;
            }

            void Save(string name)
            {
                for (var i = 0; i < 3; i++)
                {
                    Dispatcher.UIThread.RunJobs();
                    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                }
                window.CaptureRenderedFrame()!.Save(Path.Combine(images, name + ".png"), new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
            }
        }, CancellationToken.None);
    }
}
