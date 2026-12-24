using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

public static partial class Names
{
    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "con", "prn", "aux", "nul", "com1", "com2", "com3", "com4", "lpt1", "lpt2", "lpt3",
        "system", "microsoft", "avalonia", "test", "tests", "src"
    };

    public static string Project(string name)
    {
        name = name.Trim();
        return ProjectPattern().IsMatch(name) && !Reserved.Contains(name)
            ? name
            : throw new InvalidOperationException(
                "Project name: start with a letter, then use 2 to 50 letters, digits, '-' or '_'. Some names, such as System, are reserved.");
    }

    /// <summary>Names of screens, controls, functions and tables become names in the source code.</summary>
    public static string Item(string name)
    {
        name = name.Trim();
        return ItemPattern().IsMatch(name)
            ? name
            : throw new InvalidOperationException(
                $"\"{name}\" is not a valid name: start with a letter, then use only letters, digits and '_'.");
    }

    /// <summary>The project name as a namespace or package name.</summary>
    public static string Identifier(string project)
    {
        var name = project.Replace('-', '_');
        return char.ToUpperInvariant(name[0]) + name[1..];
    }

    public static string Unique(string prefix, IEnumerable<string> existing)
    {
        var taken = existing.ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var number = 1; ; number++)
        {
            if (!taken.Contains(prefix + number)) return prefix + number;
        }
    }

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_-]{1,49}$")]
    private static partial Regex ProjectPattern();

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]{0,63}$")]
    private static partial Regex ItemPattern();
}
