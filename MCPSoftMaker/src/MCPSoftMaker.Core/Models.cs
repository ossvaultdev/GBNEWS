namespace MCPSoftMaker.Core;

public enum ProjectType { Gui, WebServer, WebApi, Mobile }

/// <summary>How the screens of the project are presented to its users.</summary>
public enum NavigationMode { Windows, Mdi, Workspace, Pages, Resources, Stack, BottomTabs }

public enum RequestStatus { Pending, Running, Done, Failed }

/// <summary>A row of the metadata database. Each property is a column of the same name.</summary>
public interface IEntity
{
    long Id { get; set; }
}

public sealed class SoftProject : IEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ProjectType Type { get; set; }
    public NavigationMode Navigation { get; set; }
    public string Language { get; set; } = "";
    public string Framework { get; set; } = "";
    public string Tools { get; set; } = "";
    public string Folder { get; set; } = "";
    public string RemoteUrl { get; set; } = "";
    public bool AutoSync { get; set; }
    public string Editor { get; set; } = "";
    public string License { get; set; } = "";
    public string Author { get; set; } = "";
    public string ClaudeSession { get; set; } = "";
    public string GroupName { get; set; } = "GROUP 01";
    public bool Locked { get; set; }
    public bool ShowGrid { get; set; } = true;
    public bool ConfirmDelete { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>The name used in the source code, when it is not the one of the project: a copy keeps the names of its original.</summary>
    public string CodeName { get; set; } = "";
    /// <summary>The security options, as a comma-separated list: "library", "obfuscate", "antitamper".</summary>
    public string Security { get; set; } = "";
    public string Code => CodeName.Length > 0 ? CodeName : Name;

    /// <summary>True when the homemade security library (ciphers, TCP, post-quantum ML-KEM) is added to the project.</summary>
    public bool SecurityLibrary => Has("library") || Obfuscate || AntiTamper;
    /// <summary>True when the plain text strings of the program are hidden before it is built.</summary>
    public bool Obfuscate => Has("obfuscate");
    /// <summary>True when the finished program refuses a debugger and checks its own file.</summary>
    public bool AntiTamper => Has("antitamper");

    private bool Has(string option) => Security.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Contains(option);

    /// <summary>The same project under the name used in its source code.</summary>
    internal SoftProject ForCode()
    {
        var copy = (SoftProject)MemberwiseClone();
        copy.Name = Code;
        return copy;
    }
}

/// <summary>A finished program, ready to be used from the APPLICATIONS page.</summary>
public sealed class SoftApp : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public string Version { get; set; } = "";
    public string Notes { get; set; } = "";
    /// <summary>The built program, or nothing when it starts from the folder of its project.</summary>
    public string Program { get; set; } = "";
    public DateTime FinishedAt { get; set; } = DateTime.UtcNow;
    public long Launches { get; set; }
    public DateTime? LastLaunchedAt { get; set; }
}

/// <summary>A window, web page or API resource.</summary>
public sealed class Screen : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Notes { get; set; } = "";
    public double Width { get; set; } = 800;
    public double Height { get; set; } = 500;
    public double MapX { get; set; }
    public double MapY { get; set; }
}

/// <summary>A control placed on a screen, or an endpoint of an API resource.</summary>
public sealed class ScreenControl : IEntity
{
    public long Id { get; set; }
    public long ScreenId { get; set; }
    public string Kind { get; set; } = "";
    public string Name { get; set; } = "";
    public string Text { get; set; } = "";
    public string Notes { get; set; } = "";
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

/// <summary>Navigation from one screen to another, optionally triggered by a control.</summary>
public sealed class ScreenLink : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public long FromScreenId { get; set; }
    public long ToScreenId { get; set; }
    public long? ControlId { get; set; }
    public string Label { get; set; } = "";
}

public sealed class SoftFunction : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public string Name { get; set; } = "";
    public string Notes { get; set; } = "";
}

/// <summary>A step of a function. Target is "control:1", "screen:1", "data:1" or empty.</summary>
public sealed class FunctionNode : IEntity
{
    public long Id { get; set; }
    public long FunctionId { get; set; }
    public string Kind { get; set; } = "";
    public string Target { get; set; } = "";
    public string Detail { get; set; } = "";
    public double X { get; set; }
    public double Y { get; set; }
}

public sealed class NodeLink : IEntity
{
    public long Id { get; set; }
    public long FunctionId { get; set; }
    public long FromNodeId { get; set; }
    public long ToNodeId { get; set; }
    public string Label { get; set; } = "";
}

/// <summary>A database or a file where the created program stores its data.</summary>
public sealed class DataSource : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Location { get; set; } = "";
    /// <summary>One table per line: "Customers: Id integer, Name text".</summary>
    public string Tables { get; set; } = "";
    public string Notes { get; set; } = "";
}

/// <summary>A language model of the created program.</summary>
public sealed class AiModel : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    /// <summary>Also the name of its C# class.</summary>
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    /// <summary>The file it has learned from, or its name in Ollama.</summary>
    public string Source { get; set; } = "";
    /// <summary>Its size and its measured quality.</summary>
    public string Details { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>A prompt sent to Claude Code, or waiting for a Claude Code session.</summary>
public sealed class ClaudeRequest : IEntity
{
    public long Id { get; set; }
    public long ProjectId { get; set; }
    public string Prompt { get; set; } = "";
    public RequestStatus Status { get; set; }
    public string Result { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
