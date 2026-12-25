using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;
using MCPSoftMaker.ViewModels;
using MCPSoftMaker.Views;

namespace MCPSoftMaker.Tests;

/// <summary>The language of the interface. In this class, because the language is the same for the whole program: these tests never run beside another one.</summary>
public partial class InterfaceTests
{
    private static IEnumerable<InterfaceLanguage> Translations => Translator.Languages.Skip(1);

    [Fact]
    public void Every_language_has_every_text_with_its_parts()
    {
        var keys = Translator.Current.Dictionary("fr").Keys.Order(StringComparer.Ordinal).ToArray();
        Assert.True(keys.Length > 900);
        foreach (var language in Translations)
        {
            var words = Translator.Current.Dictionary(language.Code);
            Assert.Equal(keys, words.Keys.Order(StringComparer.Ordinal));
            foreach (var (english, text) in words)
            {
                Assert.False(string.IsNullOrWhiteSpace(text), $"{language}: {english}");
                Assert.True(Parts(english).SequenceEqual(Parts(text)), $"{language}: {english} -> {text}");
            }
        }

        static IEnumerable<string> Parts(string text) => Regex.Matches(text, @"\{\d(:t)?\}").Select(m => m.Value).Order();
    }

    [Fact]
    public Task The_language_is_chosen_at_the_top_right_and_kept() => RunAsync(() =>
    {
        using var workspace = new TemporaryWorkspace();
        var (window, model) = Open(workspace);
        Assert.Equal("en", model.Language.Code);
        var box = window.GetVisualDescendants().OfType<ComboBox>().Single(b => b.Name == "LanguageBox");
        var place = box.TranslatePoint(default, window)!.Value;
        Assert.True(place.Y < 40 && place.X + box.Bounds.Width > window.Width - 40);
        Assert.Equal(11, box.ItemCount);

        box.SelectedItem = Translator.Languages.Single(l => l.Code == "fr");
        Settle();
        Assert.Contains(window.GetVisualDescendants().OfType<Phrase>(), p => p.Text == "PROJETS");
        window.Close();

        Translator.Current.Use("en");
        var (again, next) = Open(workspace);
        Assert.Equal("fr", next.Language.Code);
        next.Language = Translator.Languages[0];
        again.Close();
        return Task.CompletedTask;
    });

    [Fact]
    public Task The_names_of_the_user_are_never_translated() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Button");
        var control = workspace.Design.AddControl(project, workspace.Store.Screens(project.Id)[0], "Button", 0, 0);
        control.Name = "Label";
        workspace.Store.Update(control);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        model.Language = Translator.Languages.Single(l => l.Code == "fr");
        Settle();
        var page = (WorkspaceViewModel)model.Page!;
        Assert.Equal("Label  (Bouton)", page.Tree[0].Children[0].Children[0].Children[0].Title);
        Assert.Equal("Button", page.Project.Name);
        page.Select(control, Stage.Design);
        Assert.Equal("Label", page.Fields.Single(f => f.Label == "Name").Value);
        // The design itself does not change: Claude reads it in English.
        Assert.Equal("Button", workspace.Store.Find<ScreenControl>(control.Id)!.Kind);
        model.Language = Translator.Languages[0];
        window.Close();
    });

    /// <summary>The pages keep the same layout in every language, and each text is translated and readable whole.</summary>
    [LayoutTheory]
    [InlineData("Pages")]
    [InlineData("PointOfSale")]
    [InlineData("ResearchTeam")]
    [InlineData("LocalChat")]
    [InlineData("DeliveryTracker")]
    [InlineData("ContactsApi")]
    public Task Every_page_keeps_its_layout_in_every_language(string name) => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var packages = new PackageService(workspace.Design, new ProjectService(workspace.Design));
        await packages.ImportAsync(Path.Combine(PackageService.ExamplesFolder, name == "Pages" ? "PointOfSale" : name), Path.Combine(workspace.Folder, "Projects"));
        workspace.Store.Add(new SoftApp { ProjectId = workspace.Store.Projects()[0].Id, Version = "1.0.0", Notes = "First", Program = "Shop.exe" });
        var (window, model) = Open(workspace);
        var problems = new SortedSet<string>(StringComparer.Ordinal);

        if (name == "Pages")
        {
            Check("new project");
            model.ShowProjectsCommand.Execute(null);
            ((ProjectsViewModel)model.Page!).Selected = ((ProjectsViewModel)model.Page!).Rows[0];
            Check("projects");
            model.ShowExamplesCommand.Execute(null);
            Check("examples");
            model.Language = Translator.Languages.Single(l => l.Code == "de");
            Assert.Contains("Bildschirme: ", ((ExamplesViewModel)model.Page!).Content);
            model.Language = Translator.Languages[0];
            model.ShowApplicationsCommand.Execute(null);
            Check("applications");
        }
        else
        {
            model.SelectedProject = model.Projects.Single();
            var page = (WorkspaceViewModel)model.Page!;
            foreach (var stage in Enum.GetValues<Stage>())
            {
                if (name != "PointOfSale" && stage is not (Stage.Design or Stage.Models or Stage.Agents or Stage.Functions)) continue;
                page.Stage = stage;
                Check($"{name} {stage}");
            }
            var store = workspace.Store;
            Select(store.Controls(store.Screens(page.Project.Id)[0].Id).FirstOrDefault(), Stage.Design);
            Select(store.Functions(page.Project.Id).FirstOrDefault(), Stage.Functions);
            Select(store.DataSources(page.Project.Id).FirstOrDefault(), Stage.Data);
            Select(store.Models(page.Project.Id).FirstOrDefault(), Stage.Models);

            void Select(object? item, Stage stage)
            {
                if (item is null) return;
                page.Select(item, stage);
                Check($"{name} {stage} selected");
            }
        }
        window.Close();
        if (Environment.GetEnvironmentVariable("SOFTMAKER_PROBLEMS") is { Length: > 0 } report) File.WriteAllLines(report + name, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems.Take(60)));

        void Check(string page)
        {
            Settle();
            var english = Places();
            foreach (var language in Translations)
            {
                model.Language = language;
                Settle();
                var places = Places();
                // The writings of some languages are one pixel higher, for each line that the user writes.
                foreach (var (name, place) in english.Where(e => !places.Contains(e)).Where(e => !places.Any(p => p.Name == e.Name && IsNear(p.Place, e.Place))).Take(3))
                {
                    problems.Add($"MOVED {language.Code} {page}: {name}, {place}");
                }
                var words = Translator.Current.Dictionary(language.Code);
                foreach (var text in window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(t.Text)))
                {
                    if (text is Phrase phrase)
                    {
                        if (phrase.Only is { } only && only != phrase.English) continue;
                        if (!Translator.Current.Knows(phrase.English!) && phrase.English != "MIT") problems.Add($"UNKNOWN {phrase.English} ({page})");
                        else if (phrase.IsCut) problems.Add($"CUT {language.Code} {phrase.Bounds.Width:0}x{phrase.Bounds.Height:0} {phrase.English} -> {phrase.Text}");
                    }
                    else if (text.Text != "DELETE" && words.TryGetValue(text.Text!, out var other) && other != text.Text
                        && !words.Values.Contains(text.Text)) problems.Add($"ENGLISH {text.Text} ({page})");
                }
            }
            model.Language = Translator.Languages[0];
            Settle();
            Assert.Subset(Places(), english);
        }

        static bool IsNear(Rect one, Rect other) =>
            Math.Abs(one.X - other.X) <= 1 && Math.Abs(one.Y - other.Y) <= 6 && Math.Abs(one.Width - other.Width) <= 2 && Math.Abs(one.Height - other.Height) <= 4;

        // Not the texts and what is as wide as its text, nor the mark of the selected item, which is animated,
        // nor the rows that a list prepares below its visible part.
        HashSet<(string Name, Rect Place)> Places() => window.GetVisualDescendants().OfType<Control>().Where(c => c.IsEffectivelyVisible && c is not (TextBlock or StackPanel or TextPresenter) && c.GetType() != typeof(Panel) && c.Name != "SelectionIndicator")
            .Select(c => (Control: c, Name: c.GetType().Name + " " + c.Name, Place: new Rect(c.TranslatePoint(default, window) ?? default, c.Bounds.Size)))
            .Where(c => c.Control.FindAncestorOfType<VirtualizingStackPanel>() is not { } rows || rows.FindAncestorOfType<ScrollViewer>() is not { } list
                || c.Place.Y < (list.TranslatePoint(default, window)?.Y ?? 0) + list.Bounds.Height)
            .Select(c => (c.Name, c.Place)).ToHashSet();
    });
}

/// <summary>
/// Runs on Windows only, and is shown as skipped elsewhere. The test compares the place of each element between the
/// languages at the pixel. It needs the fonts of the Chinese, Japanese, Arabic and Hindi writings to measure them like
/// Windows: macOS measures them differently, and the Linux image of the build carries none of them, so there the panels
/// that size to their content move and the check cannot hold. The window still works on both, the other interface tests
/// run there, and every text is still checked for its translation and its parts by the language test on all systems.
/// </summary>
public sealed class LayoutTheoryAttribute : TheoryAttribute
{
    public LayoutTheoryAttribute()
    {
        if (!OperatingSystem.IsWindows()) Skip = "The pixel layout depends on the fonts and the text measurement of the system.";
    }
}
