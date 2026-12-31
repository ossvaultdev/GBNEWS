using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Creation;

namespace OmniAI.Desktop.ViewModels;

/// <summary>The drawing where several models become one.</summary>
public sealed partial class CombineViewModel : ViewModelBase
{
    private readonly List<CombinedBox> _boxes = [];
    private readonly List<CombinedLink> _links = [];
    private bool _filling;

    public CombineViewModel() => Clear();

    /// <summary>The names of the models of the project.</summary>
    public ObservableCollection<string> Available { get; } = [];

    public IReadOnlyList<CombinedBox> Boxes => _boxes;

    public IReadOnlyList<CombinedLink> Links => _links;

    public CombinedBox? Box { get; private set; }

    public CombinedLink? Link { get; private set; }

    /// <summary>The drawing must be shown again.</summary>
    public event Action? Changed;

    [ObservableProperty]
    private string boxName = string.Empty;

    [ObservableProperty]
    private string boxText = string.Empty;

    [ObservableProperty]
    private string when = string.Empty;

    [ObservableProperty]
    private string selected = string.Empty;

    public bool IsModel => Box?.Kind == CombinedModel.Model;

    public bool IsLink => Link is not null;

    public bool CanDelete => Link is not null || Box?.Kind is CombinedModel.Model or CombinedModel.Vote;

    public bool HasNoModel => Available.Count == 0;

    [RelayCommand]
    public void Clear() => Load(
        [new(CombinedModel.Start, CombinedModel.Start, X: 24, Y: 96), new(CombinedModel.Answer, CombinedModel.Answer, X: 552, Y: 96)], []);

    public void Load(IReadOnlyList<CombinedBox> boxes, IReadOnlyList<CombinedLink> links)
    {
        _boxes.Clear();
        _links.Clear();
        _boxes.AddRange(boxes);
        _links.AddRange(links);
        Select(null, null);
    }

    public void Offer(IEnumerable<string> models)
    {
        Available.Clear();
        foreach (var model in models)
        {
            Available.Add(model);
        }

        OnPropertyChanged(nameof(HasNoModel));
    }

    [RelayCommand]
    private void Add(string model) => AddBox(model, CombinedModel.Model, model);

    [RelayCommand]
    private void AddVote() => AddBox(CombinedModel.Vote, CombinedModel.Vote, string.Empty);

    private void AddBox(string name, string kind, string model)
    {
        var free = name;
        for (var i = 2; _boxes.Any(b => Same(b.Name, free)); i++)
        {
            free = name + i;
        }

        // The boxes fill the middle, one below the other.
        var y = 24;
        while (_boxes.Any(b => Math.Abs(b.X - 288) < 156 && Math.Abs(b.Y - y) < 72))
        {
            y += 24;
        }

        var box = new CombinedBox(free, kind, model, X: 288, Y: y);
        _boxes.Insert(_boxes.Count - 1, box);
        Select(box, null);
    }

    public void Connect(int from, int to)
    {
        var (a, b) = (_boxes[from], _boxes[to]);
        if (a == b || a.Kind == CombinedModel.Answer || b.Kind == CombinedModel.Start || _links.Any(l => l.From == a.Name && l.To == b.Name))
        {
            return;
        }

        var link = new CombinedLink(a.Name, b.Name);
        _links.Add(link);
        Select(null, link);
    }

    public void Move(int index, double x, double y) => Change(_boxes[index], _boxes[index] with { X = x, Y = y });

    public void Select(CombinedBox? box, CombinedLink? link)
    {
        (Box, Link, _filling) = (box, link, true);
        (BoxName, BoxText, When) = (box?.Name ?? string.Empty, box?.Text ?? string.Empty, link?.When ?? string.Empty);
        Selected = box?.Name ?? (link is null ? string.Empty : $"{link.From} → {link.To}");
        _filling = false;
        Tell();
    }

    [RelayCommand]
    private void Delete()
    {
        if (Link is { } link)
        {
            _links.Remove(link);
        }
        else if (Box is { } box && CanDelete)
        {
            _boxes.Remove(box);
            _links.RemoveAll(l => l.From == box.Name || l.To == box.Name);
        }

        Select(null, null);
    }

    partial void OnBoxNameChanged(string value)
    {
        value = value.Trim();

        // The other boxes use this name between braces: letters and digits only.
        if (_filling || Box is not { } box || value.Length == 0 || !value.All(c => char.IsLetterOrDigit(c) || c == '_')
            || _boxes.Any(b => b != box && Same(b.Name, value)))
        {
            return;
        }

        Change(box, box with { Name = value });
        for (var i = 0; i < _links.Count; i++)
        {
            _links[i] = _links[i] with
            {
                From = _links[i].From == box.Name ? value : _links[i].From,
                To = _links[i].To == box.Name ? value : _links[i].To
            };
        }

        Selected = value;
        Tell();
    }

    partial void OnBoxTextChanged(string value)
    {
        if (!_filling && Box is { } box)
        {
            Change(box, box with { Text = value });
        }
    }

    partial void OnWhenChanged(string value)
    {
        if (!_filling && Link is { } link)
        {
            var changed = link with { When = value.Trim() };
            _links[_links.IndexOf(link)] = changed;
            Link = changed;
            Tell();
        }
    }

    private void Change(CombinedBox box, CombinedBox changed)
    {
        _boxes[_boxes.IndexOf(box)] = changed;
        if (Box == box)
        {
            Box = changed;
        }
    }

    private void Tell()
    {
        OnPropertyChanged(nameof(IsModel));
        OnPropertyChanged(nameof(IsLink));
        OnPropertyChanged(nameof(CanDelete));
        Changed?.Invoke();
    }

    private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
}
