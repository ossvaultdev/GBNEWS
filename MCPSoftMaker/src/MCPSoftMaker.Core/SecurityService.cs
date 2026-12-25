using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

/// <summary>
/// Puts the security options of a project in place: the homemade security library, a hardened Release build,
/// the string obfuscation and the anti-tamper seal. Everything is homemade, with no outside package. The steps
/// can be run again without harm.
/// </summary>
public static partial class SecurityService
{
    private const string PropsFile = "Directory.Build.props";
    private const string HiddenMarker = ".Protection.Hidden(\"";

    /// <summary>Adds the library, the hardened build and the obfuscation key the project asked for. Safe to run again.</summary>
    public static void PrepareProject(SoftProject project)
    {
        if (!project.SecurityLibrary) return;
        if (project.Language == "rust")
        {
            RustScaffolder.WriteSecurity(project);
            return;
        }
        // The C# security library and obfuscation.
        if (project.Language != "csharp") return;
        if (!ModelProject.HasSecurity(project)) ModelProject.WriteSecurity(project);

        if (project.AntiTamper || project.Obfuscate) WriteHardening(project);
        if (project.Obfuscate) EnsureStringKey(project);
    }

    /// <summary>Hides the plain strings in the C# sources of the program, outside the security library itself.</summary>
    /// <returns>How many strings were hidden.</returns>
    public static int ObfuscateSources(SoftProject project)
    {
        if (!project.Obfuscate || !ModelProject.HasSecurity(project)) return 0;
        var key = EnsureStringKey(project);
        var space = ModelProject.SecurityNamespace(project);
        var root = Path.Combine(project.Folder, "src");
        if (!Directory.Exists(root)) return 0;

        var securityFolder = Path.Combine(project.Folder, "src", $"{project.Code}.Security") + Path.DirectorySeparatorChar;
        var hidden = 0;
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            if (file.StartsWith(securityFolder, StringComparison.OrdinalIgnoreCase)) continue;        // Never obfuscate the library itself.
            if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") ||
                file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")) continue;
            var text = File.ReadAllText(file);
            if (text.Contains(HiddenMarker, StringComparison.Ordinal)) continue;                       // Already obfuscated.
            var (changed, count) = Obfuscator.HideStrings(text, space, key);
            if (count > 0)
            {
                File.WriteAllText(file, changed.ReplaceLineEndings("\n"));
                hidden += count;
            }
        }
        return hidden;
    }

    /// <summary>Writes the hash of the built program into the guard, so a later change to the file is noticed.</summary>
    /// <param name="programAssembly">The built .dll or .exe of the program.</param>
    /// <returns>True when the hash was written (the security library must then be built again).</returns>
    public static bool Seal(SoftProject project, string programAssembly)
    {
        if (!project.AntiTamper || !ModelProject.HasSecurity(project) || !File.Exists(programAssembly)) return false;
        using var stream = File.OpenRead(programAssembly);
        var hash = Convert.ToHexStringLower(SHA256.HashData(stream));
        var path = ProtectionPath(project);
        var text = File.ReadAllText(path);
        var updated = ExpectedHashPattern().Replace(text, $"public const string ExpectedHash = \"{hash}\";", 1);
        if (updated == text) return false;
        File.WriteAllText(path, updated.ReplaceLineEndings("\n"));
        return true;
    }

    private static void WriteHardening(SoftProject project)
    {
        // Scoped to the Release build so development stays easy. These settings strip the symbols and the
        // debugger support, which is what "not debuggable in production" means for a .NET program.
        var path = Path.Combine(project.Folder, PropsFile);
        if (File.Exists(path) && File.ReadAllText(path).Contains("MCPSoftMaker security hardening", StringComparison.Ordinal)) return;
        ModelProject.Write(project, PropsFile, """
            <Project>

              <!-- MCPSoftMaker security hardening. Applies only to the Release (production) build. -->
              <PropertyGroup Condition="'$(Configuration)' == 'Release'">
                <DebugType>none</DebugType>
                <DebugSymbols>false</DebugSymbols>
                <Optimize>true</Optimize>
                <Deterministic>true</Deterministic>
                <DebuggerSupport>false</DebuggerSupport>
                <StackTraceSupport>false</StackTraceSupport>
                <EventSourceSupport>false</EventSourceSupport>
                <UseSystemResourceKeys>true</UseSystemResourceKeys>
                <GenerateDocumentationFile>false</GenerateDocumentationFile>
              </PropertyGroup>

            </Project>

            """);
    }

    /// <summary>Makes sure the copied guard has a random per-project string key, and returns it.</summary>
    private static byte[] EnsureStringKey(SoftProject project)
    {
        var path = ProtectionPath(project);
        var text = File.ReadAllText(path);
        var match = StringKeyPattern().Match(text);
        if (match.Success && match.Groups[1].Value.Length == 66 && !IsDefault(match.Groups[1].Value))
            return Convert.FromHexString(match.Groups[1].Value);

        var key = RandomNumberGenerator.GetBytes(33); // A length that is not a multiple of common block sizes.
        var hex = Convert.ToHexStringLower(key);
        var updated = StringKeyPattern().Replace(text, $"Convert.FromHexString(\"{hex}\")", 1);
        File.WriteAllText(path, updated.ReplaceLineEndings("\n"));
        return key;

        static bool IsDefault(string hex) => hex.StartsWith("4d4350536f66744d616b65724b6579", StringComparison.Ordinal);
    }

    private static string ProtectionPath(SoftProject project) =>
        Path.Combine(project.Folder, "src", $"{project.Code}.Security", "Protection.cs");

    [GeneratedRegex(@"public const string ExpectedHash = ""[^""]*"";")] private static partial Regex ExpectedHashPattern();
    [GeneratedRegex(@"Convert\.FromHexString\(""([0-9a-fA-F]*)""\)")] private static partial Regex StringKeyPattern();
}
